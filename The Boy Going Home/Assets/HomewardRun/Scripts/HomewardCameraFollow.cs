using UnityEngine;

namespace HomewardRun
{
    public class HomewardCameraFollow : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] Vector3 offset = new Vector3(1.8f, 5.2f, -11f);
        [SerializeField] float smoothTime = 0.18f;

        Vector3 velocity;

        public void SetTarget(Transform value)
        {
            target = value;
        }

        void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 desired = target.position + offset;
            desired.z = offset.z;
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(17f, 0f, 0f), Time.deltaTime * 6f);
        }
    }
}
