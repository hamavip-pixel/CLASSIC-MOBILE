using UnityEngine;

namespace ClassicMobile
{
    public class BattleRoyaleMatchManager : MonoBehaviour
    {
        public Vector3 zoneCenter;
        public float startingRadius = 450f;
        public float finalRadius = 20f;
        public float matchDuration = 900f;
        public float damageOutsideZonePerSecond = 2f;

        public float Elapsed { get; private set; }
        public float CurrentRadius { get; private set; }
        public bool MatchRunning { get; private set; }

        void Start()
        {
            CurrentRadius = startingRadius;
            MatchRunning = true;
        }

        void Update()
        {
            if (!MatchRunning) return;
            Elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(Elapsed / Mathf.Max(1f, matchDuration));
            CurrentRadius = Mathf.Lerp(startingRadius, finalRadius, t);
        }

        public bool IsInsideSafeZone(Vector3 position)
        {
            Vector2 p = new Vector2(position.x, position.z);
            Vector2 c = new Vector2(zoneCenter.x, zoneCenter.z);
            return Vector2.Distance(p, c) <= CurrentRadius;
        }

        public float GetOutsideZoneDamage(Vector3 position)
            => IsInsideSafeZone(position) ? 0f : damageOutsideZonePerSecond * Time.deltaTime;
    }
}
