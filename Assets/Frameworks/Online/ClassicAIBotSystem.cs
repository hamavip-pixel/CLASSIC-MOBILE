
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ClassicAIBotSystem : MonoBehaviour
{
    public static ClassicAIBotSystem Instance;

    public enum BotDifficulty
    {
        Easy,
        Normal,
        Hard
    }

    [Header("Bot Settings")]
    public GameObject botPrefab;
    public Transform[] spawnPoints;
    public string playerTag = "Player";

    [Header("Match Settings")]
    [Range(2, 100)] public int maximumPlayers = 100;
    [Range(0, 99)] public int minimumBots = 5;
    public bool fillEmptySlotsWithBots = true;

    [Header("Difficulty")]
    public BotDifficulty difficulty = BotDifficulty.Normal;

    [Header("Active Bots")]
    public List<GameObject> activeBots = new List<GameObject>();

    public int RealPlayers { get; private set; }
    public int BotCount => activeBots.Count;

    public event Action OnBotsUpdated;

    private bool matchStarted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    // بانگکردنی ئەم فانکشنە لە کاتی دەستپێکردنی یاری
    public void StartMatch(int realPlayers)
    {
        if (botPrefab == null)
        {
            Debug.LogError("CLASSIC MOBILE: Bot Prefab is missing!");
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("CLASSIC MOBILE: No bot spawn points!");
            return;
        }

        RealPlayers = Mathf.Clamp(realPlayers, 1, maximumPlayers);
        matchStarted = true;

        UpdateBotCount();
    }

    public void SetRealPlayerCount(int count)
    {
        RealPlayers = Mathf.Clamp(count, 0, maximumPlayers);

        if (matchStarted)
            UpdateBotCount();
    }

    public void UpdateBotCount()
    {
        if (!matchStarted || !fillEmptySlotsWithBots)
            return;

        int availableSlots = Mathf.Max(
            0, maximumPlayers - RealPlayers
        );

        int desiredBots = Mathf.Min(
            availableSlots,
            Mathf.Max(minimumBots, availableSlots)
        );

        while (activeBots.Count < desiredBots)
            SpawnBot();

        while (activeBots.Count > desiredBots)
            RemoveLastBot();

        OnBotsUpdated?.Invoke();
    }

    private void SpawnBot()
    {
        if (spawnPoints.Length == 0 || botPrefab == null)
            return;

        Transform point = spawnPoints[
            UnityEngine.Random.Range(0, spawnPoints.Length)
        ];

        NavMeshHit hit;

        if (!NavMesh.SamplePosition(
            point.position,
            out hit,
            5f,
            NavMesh.AllAreas))
        {
            Debug.LogWarning("No NavMesh near bot spawn point.");
            return;
        }

        GameObject bot = Instantiate(
            botPrefab,
            hit.position,
            point.rotation
        );

        ClassicAIBotController controller =
            bot.GetComponent<ClassicAIBotController>();

        if (controller == null)
            controller = bot.AddComponent<ClassicAIBotController>();

        controller.SetDifficulty(difficulty);
        controller.SetPlayerTag(playerTag);

        activeBots.Add(bot);
        OnBotsUpdated?.Invoke();
    }

    public void RemoveBot(GameObject bot)
    {
        if (bot == null)
            return;

        if (activeBots.Remove(bot))
        {
            Destroy(bot);
            OnBotsUpdated?.Invoke();
        }
    }

    private void RemoveLastBot()
    {
        if (activeBots.Count == 0)
            return;

        GameObject bot = activeBots[activeBots.Count - 1];

        activeBots.RemoveAt(activeBots.Count - 1);

        if (bot != null)
            Destroy(bot);
    }

    public void BotDied(GameObject bot)
    {
        RemoveBot(bot);
    }

    public void EndMatch()
    {
        matchStarted = false;

        foreach (GameObject bot in activeBots)
        {
            if (bot != null)
                Destroy(bot);
        }

        activeBots.Clear();
        RealPlayers = 0;

        OnBotsUpdated?.Invoke();
    }
}

public class ClassicAIBotController : MonoBehaviour
{
    [Header("AI Settings")]
    public float detectionRange = 45f;
    public float attackRange = 25f;
    public float movementSpeed = 3.5f;
    public float fireRate = 1f;
    public float damage = 10f;
    public float accuracy = 0.75f;

    [Header("Bot Health")]
    public float health = 100f;

    [Header("References")]
    public Transform aimPoint;
    public Transform firePoint;

    private NavMeshAgent agent;
    private Transform target;
    private string targetTag = "Player";

    private float nextFireTime;
    private float searchTimer;
    private bool dead;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        if (agent == null)
            agent = gameObject.AddComponent<NavMeshAgent>();

        agent.speed = movementSpeed;
        agent.stoppingDistance = attackRange * 0.7f;
    }

    private void Update()
    {
        if (dead)
            return;

        searchTimer -= Time.deltaTime;

        if (searchTimer <= 0f)
        {
            searchTimer = 1f;
            FindTarget();
        }

        if (target == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            target.position
        );

        if (distance > detectionRange)
        {
            target = null;
            agent.isStopped = false;
            return;
        }

        if (distance > attackRange)
        {
            MoveToTarget();
        }
        else
        {
            AttackTarget();
        }
    }

    public void SetDifficulty(
        ClassicAIBotSystem.BotDifficulty level)
    {
        switch (level)
        {
            case ClassicAIBotSystem.BotDifficulty.Easy:
                health = 80f;
                movementSpeed = 2.5f;
                damage = 7f;
                fireRate = 1.5f;
                accuracy = 0.45f;
                break;

            case ClassicAIBotSystem.BotDifficulty.Normal:
                health = 100f;
                movementSpeed = 3.5f;
                damage = 10f;
                fireRate = 1f;
                accuracy = 0.70f;
                break;

            case ClassicAIBotSystem.BotDifficulty.Hard:
                health = 120f;
                movementSpeed = 4.5f;
                damage = 15f;
                fireRate = 0.65f;
                accuracy = 0.90f;
                break;
        }

        if (agent != null)
            agent.speed = movementSpeed;
    }

    public void SetPlayerTag(string tag)
    {
        if (!string.IsNullOrEmpty(tag))
            targetTag = tag;
    }

    private void FindTarget()
    {
        GameObject[] players;

        try
        {
            players = GameObject.FindGameObjectsWithTag(targetTag);
        }
        catch (UnityException)
        {
            Debug.LogWarning("Player tag does not exist.");
            return;
        }

        Transform closest = null;
        float closestDistance = detectionRange;

        foreach (GameObject player in players)
        {
            if (player == null || player == gameObject)
                continue;

            float distance = Vector3.Distance(
                transform.position,
                player.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = player.transform;
            }
        }

        target = closest;
    }

    private void MoveToTarget()
    {
        if (agent == null || !agent.isOnNavMesh)
            return;

        agent.isStopped = false;
        agent.SetDestination(target.position);
    }

    private void AttackTarget()
    {
        if (agent != null && agent.isOnNavMesh)
            agent.isStopped = true;

        Vector3 targetPosition = target.position;

        Vector3 direction = (
            targetPosition - transform.position
        ).normalized;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion rotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotation,
                Time.deltaTime * 6f
            );
        }

        if (Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            FireAtTarget();
        }
    }

    private void FireAtTarget()
    {
        if (target == null)
            return;

        Vector3 origin = firePoint != null
            ? firePoint.position
            : transform.position + Vector3.up * 1.4f;

        Vector3 destination = target.position + Vector3.up;

        Vector3 direction = (
            destination - origin
        ).normalized;

        float spread = (1f - accuracy) * 8f;

        direction += UnityEngine.Random.insideUnitSphere *
                     spread * 0.01f;

        if (Physics.Raycast(
            origin,
            direction.normalized,
            out RaycastHit hit,
            attackRange))
        {
            if (hit.transform.root == target.root)
            {
                ClassicAIBotHealth playerHealth =
                    hit.transform.GetComponentInParent<ClassicAIBotHealth>();

                if (playerHealth != null)
                    playerHealth.TakeDamage(damage);
            }
        }
    }

    public void TakeDamage(float amount)
    {
        if (dead || amount <= 0f)
            return;

        health -= amount;

        if (health <= 0f)
            Die();
    }

    private void Die()
    {
        if (dead)
            return;

        dead = true;

        if (agent != null && agent.isOnNavMesh)
            agent.isStopped = true;

        if (ClassicAIBotSystem.Instance != null)
            ClassicAIBotSystem.Instance.BotDied(gameObject);
        else
            Destroy(gameObject);
    }
}

// نمونەی سیستەمی تەندروستی بۆ یاریزانی AI
public class ClassicAIBotHealth : MonoBehaviour
{
    public float health = 100f;

    public void TakeDamage(float amount)
    {
        if (amount <= 0f || health <= 0f)
            return;

        health -= amount;

        if (health <= 0f)
        {
            health = 0f;
            Debug.Log("Player eliminated by AI bot.");
        }
    }
}
