using UnityEngine;

namespace HomewardRun
{
    [RequireComponent(typeof(Rigidbody))]
    public class WindableObstacle : MonoBehaviour
    {
        public enum WindResponse
        {
            PushAway,
            BreakApart,
            Immovable
        }

        [SerializeField] WindResponse response = WindResponse.PushAway;
        [SerializeField] float resistance = 1f;
        [SerializeField] ParticleSystem breakParticles;

        Rigidbody body;
        bool consumed;

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.isKinematic = true;
        }

        public void ReceiveWind(Vector3 direction, float strength, Vector3 source)
        {
            if (consumed || response == WindResponse.Immovable)
            {
                return;
            }

            if (response == WindResponse.BreakApart)
            {
                consumed = true;
                if (breakParticles != null)
                {
                    ParticleSystem burst = Instantiate(breakParticles, transform.position + Vector3.up * 0.5f, Quaternion.identity);
                    burst.Play(true);
                    Destroy(burst.gameObject, 2f);
                }
                Destroy(gameObject, 0.08f);
                return;
            }

            body.isKinematic = false;
            Vector3 force = (direction + Vector3.up * 0.18f).normalized * (strength / Mathf.Max(0.2f, resistance));
            body.AddForce(force, ForceMode.Impulse);
            body.AddTorque(Vector3.Cross(Vector3.up, direction) * strength * 0.25f, ForceMode.Impulse);
        }
    }
}


