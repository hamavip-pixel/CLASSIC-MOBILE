
// File: Assets/Frameworks/Security/ClassicAntiCheat.cs

using UnityEngine;
using System.Collections.Generic;

public class ClassicAntiCheat : MonoBehaviour
{
    public static ClassicAntiCheat Instance { get; private set; }

    [Header("Security Settings")]
    public float maximumMovementSpeed = 8f;
    public float maximumDamage = 150f;
    public int maximumViolations = 3;

    private Dictionary<string, int> playerViolations =
        new Dictionary<string, int>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public bool ValidateMovement(
        Vector3 previousPosition,
        Vector3 currentPosition,
        float elapsedTime)
    {
        if (elapsedTime <= 0f)
            return RegisterViolation("Invalid movement time");

        float speed =
            Vector3.Distance(previousPosition, currentPosition)
            / elapsedTime;

        if (speed > maximumMovementSpeed * 1.25f)
            return RegisterViolation("Suspicious movement");

        return true;
    }

    public bool ValidateDamage(float damage)
    {
        if (damage < 0f || damage > maximumDamage)
            return RegisterViolation("Invalid damage");

        return true;
    }

    public bool ValidateAmmo(int ammo, int magazineSize)
    {
        if (ammo < 0 || ammo > magazineSize)
            return RegisterViolation("Invalid ammunition");

        return true;
    }

    public bool ValidateHealth(float health, float maximumHealth)
    {
        if (health < 0f || health > maximumHealth)
            return RegisterViolation("Invalid health");

        return true;
    }

    public bool ValidateCurrency(int amount)
    {
        if (amount < 0)
            return RegisterViolation("Invalid currency");

        return true;
    }

    private bool RegisterViolation(string reason)
    {
        Debug.LogWarning(
            "HAMA ANTI-CHEAT: " + reason
        );

        return false;
    }

    public void RegisterServerViolation(string playerId)
    {
        if (string.IsNullOrEmpty(playerId))
            return;

        if (!playerViolations.ContainsKey(playerId))
            playerViolations[playerId] = 0;

        playerViolations[playerId]++;

        if (playerViolations[playerId] >= maximumViolations)
        {
            Debug.LogWarning(
                "HAMA ANTI-CHEAT: Player requires server review: "
                + playerId
            );
        }
    }
}
