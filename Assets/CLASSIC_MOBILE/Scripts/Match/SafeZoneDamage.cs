using UnityEngine;

namespace ClassicMobile
{
    [RequireComponent(typeof(PlayerHealth))]
    public class SafeZoneDamage : MonoBehaviour
    {
        public BattleRoyaleMatchManager matchManager;
        PlayerHealth health;

        void Awake() => health = GetComponent<PlayerHealth>();

        void Update()
        {
            if (matchManager == null) return;
            float damage = matchManager.GetOutsideZoneDamage(transform.position);
            if (damage > 0f) health.ApplyDamage(damage);
        }
    }
}
