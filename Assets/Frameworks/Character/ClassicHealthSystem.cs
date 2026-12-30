
// File: Assets/Frameworks/Character/ClassicHealthSystem.cs

using UnityEngine;
using System;

public class ClassicHealthSystem : MonoBehaviour
{
    [Header("Health Settings")]
    public float maximumHealth = 100f;
    public float currentHealth = 100f;

    [Header("Armor Settings")]
    public float armor = 0f;
    public float maximumArmor = 100f;

    [Header("Status")]
    public bool isDead = false;

    public event Action<float, float> OnHealthChanged;
    public event Action<float, float> OnArmorChanged;
    public event Action OnPlayerDied;

    private void Start()
    {
        currentHealth = Mathf.Clamp(currentHealth, 0f, maximumHealth);
        armor = Mathf.Clamp(armor, 0f, maximumArmor);
        UpdateHealthUI();
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        float remainingDamage = damage;

        if (armor > 0f)
        {
            float absorbedDamage = Mathf.Min(armor, remainingDamage);
            armor -= absorbedDamage;
            remainingDamage -= absorbedDamage;

            OnArmorChanged?.Invoke(armor, maximumArmor);
        }

        currentHealth -= remainingDamage;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maximumHealth);

        UpdateHealthUI();

        if (currentHealth <= 0f)
            Die();
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        currentHealth = Mathf.Clamp(
            currentHealth + amount, 0f, maximumHealth
        );

        UpdateHealthUI();
    }

    public void AddArmor(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        armor = Mathf.Clamp(
            armor + amount, 0f, maximumArmor
        );

        OnArmorChanged?.Invoke(armor, maximumArmor);
    }

    public void UseMedkit()
    {
        Heal(100f);
    }

    public void UseSmallMedkit()
    {
        Heal(25f);
    }

    public void Revive()
    {
        isDead = false;
        currentHealth = maximumHealth * 0.5f;

        UpdateHealthUI();
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        currentHealth = 0f;

        OnPlayerDied?.Invoke();

        Debug.Log("CLASSIC MOBILE: Player Eliminated");
    }

    private void UpdateHealthUI()
    {
        OnHealthChanged?.Invoke(currentHealth, maximumHealth);
    }

    public float GetHealthPercentage()
    {
        return maximumHealth > 0f
            ? currentHealth / maximumHealth
            : 0f;
    }

    public float GetArmorPercentage()
    {
        return maximumArmor > 0f
            ? armor / maximumArmor
            : 0f;
    }
}
