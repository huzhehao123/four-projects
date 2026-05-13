using UnityEngine;

namespace HomewardRun
{
    public class WarmLightFlicker : MonoBehaviour
    {
        [SerializeField] float baseIntensity = 2.2f;
        [SerializeField] float variation = 0.35f;
        [SerializeField] float speed = 4f;

        Light lamp;

        void Awake()
        {
            lamp = GetComponent<Light>();
        }

        void Update()
        {
            if (lamp == null)
            {
                return;
            }

            float pulse = Mathf.PerlinNoise(Time.time * speed, 0.37f);
            lamp.intensity = baseIntensity + (pulse - 0.5f) * variation;
        }
    }
}
