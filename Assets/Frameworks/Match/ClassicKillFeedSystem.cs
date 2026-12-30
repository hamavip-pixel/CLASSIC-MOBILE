
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ClassicKillFeedSystem : MonoBehaviour
{
    public static ClassicKillFeedSystem Instance;

    [Serializable]
    public class KillMessage
    {
        public string killerName;
        public string victimName;
        public string weaponName;
        public bool headshot;
        public bool wasKnocked;
        public float createdAt;
    }

    [Header("Kill Feed Settings")]
    public int maximumMessages = 5;
    public float messageDuration = 6f;
    public float updateInterval = 0.2f;

    [Header("UI")]
    public Transform feedContainer;
    public GameObject messagePrefab;

    [Header("Colors")]
    public Color killerColor = Color.white;
    public Color victimColor = Color.red;
    public Color headshotColor = Color.yellow;

    private readonly List<KillMessage> messages =
        new List<KillMessage>();

    private readonly List<GameObject> spawnedObjects =
        new List<GameObject>();

    private float nextUpdate;

    public event Action<KillMessage> OnKillAdded;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Update()
    {
        if (Time.unscaledTime < nextUpdate)
            return;

        nextUpdate = Time.unscaledTime + updateInterval;

        RemoveExpiredMessages();
    }

    public void AddKill(
        string killer,
        string victim,
        string weapon,
        bool headshot = false)
    {
        AddMessage(killer, victim, weapon, headshot, false);
    }

    public void AddKnock(
        string attacker,
        string victim,
        string weapon)
    {
        AddMessage(attacker, victim, weapon, false, true);
    }

    private void AddMessage(
        string killer,
        string victim,
        string weapon,
        bool headshot,
        bool knocked)
    {
        if (string.IsNullOrWhiteSpace(killer) ||
            string.IsNullOrWhiteSpace(victim))
            return;

        KillMessage message = new KillMessage
        {
            killerName = killer,
            victimName = victim,
            weaponName = string.IsNullOrWhiteSpace(weapon)
                ? "Unknown"
                : weapon,
            headshot = headshot,
            wasKnocked = knocked,
            createdAt = Time.unscaledTime
        };

        messages.Insert(0, message);

        while (messages.Count > maximumMessages)
            messages.RemoveAt(messages.Count - 1);

        CreateUI(message);

        OnKillAdded?.Invoke(message);
    }

    private void CreateUI(KillMessage message)
    {
        if (feedContainer == null || messagePrefab == null)
            return;

        GameObject item = Instantiate(
            messagePrefab,
            feedContainer
        );

        Text label = item.GetComponentInChildren<Text>();

        if (label != null)
        {
            string status = message.wasKnocked
                ? " KNOCKED "
                : " ELIMINATED ";

            string head = message.headshot
                ? " [HEADSHOT]"
                : "";

            label.text =
                message.killerName +
                status +
                message.victimName +
                "  [" + message.weaponName + "]" +
                head;

            label.color = message.headshot
                ? headshotColor
                : killerColor;
        }

        spawnedObjects.Add(item);
    }

    private void RemoveExpiredMessages()
    {
        for (int i = messages.Count - 1; i >= 0; i--)
        {
            if (Time.unscaledTime - messages[i].createdAt <
                messageDuration)
                continue;

            messages.RemoveAt(i);

            if (i < spawnedObjects.Count)
            {
                if (spawnedObjects[i] != null)
                    Destroy(spawnedObjects[i]);

                spawnedObjects.RemoveAt(i);
            }
        }
    }

    public void ClearFeed()
    {
        messages.Clear();

        foreach (GameObject item in spawnedObjects)
        {
            if (item != null)
                Destroy(item);
        }

        spawnedObjects.Clear();
    }

    public List<KillMessage> GetMessages()
    {
        return new List<KillMessage>(messages);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
