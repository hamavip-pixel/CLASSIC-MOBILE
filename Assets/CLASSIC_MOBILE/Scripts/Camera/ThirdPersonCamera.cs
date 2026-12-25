using UnityEngine;

namespace ClassicMobile
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        public Transform target;
        public Transform lookTarget;
        public float distance = 4.5f;
        public float height = 1.2f;
        public float sensitivity = 120f;
        public float minPitch = -25f;
        public float maxPitch = 65f;
        public float smooth = 12f;

        float yaw;
        float pitch = 15f;

        void Start()
        {
            if (target != null) yaw = target.eulerAngles.y;
        }

        void LateUpdate()
        {
            if (target == null) return;

            Vector2 look = MobileInput.Look;
#if UNITY_EDITOR || UNITY_STANDALONE
            look += new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
#endif
            yaw += look.x * sensitivity * Time.deltaTime;
            pitch = Mathf.Clamp(pitch - look.y * sensitivity * Time.deltaTime, minPitch, maxPitch);

            Vector3 focus = lookTarget != null ? lookTarget.position : target.position + Vector3.up * height;
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 desired = focus - rotation * Vector3.forward * distance;
            transform.position = Vector3.Lerp(transform.position, desired, smooth * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(focus - transform.position), smooth * Time.deltaTime);
        }
    }
}
