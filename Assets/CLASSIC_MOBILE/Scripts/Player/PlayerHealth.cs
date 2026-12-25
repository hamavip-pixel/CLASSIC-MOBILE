using UnityEngine;

namespace ClassicMobile
{
    public class PlayerHealth : MonoBehaviour
    {
        public float maxHealth = 100f;
        public float CurrentHealth { get; private set; }

        void Awake() => CurrentHealth = maxHealth;

        public void ApplyDamage(float amount)
        {
            if (amount <= 0f || CurrentHealth <= 0f) return;
            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            if (CurrentHealth <= 0f) Debug.Log($"{name} eliminated.");
        }

        public void Heal(float amount)
        {
            if (amount <= 0f || CurrentHealth <= 0f) return;
            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        }
    }
}
