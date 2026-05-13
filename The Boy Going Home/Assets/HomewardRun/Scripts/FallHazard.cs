using System.Collections.Generic;
using UnityEngine;

namespace HomewardRun
{
    public class FallHazard : MonoBehaviour
    {
        static readonly List<FallHazard> Hazards = new List<FallHazard>();

        [SerializeField] Vector3 fallPush = new Vector3(0.25f, -1f, 0f);
        [SerializeField] bool randomizeOnReset = true;
        [SerializeField] Vector2 randomXRange = new Vector2(4f, 42f);
        [SerializeField] Vector2 randomZRange = new Vector2(-2f, 2f);
        [SerializeField] Vector2 randomYawRange = new Vector2(-12f, 12f);
        [SerializeField] Vector2 randomWidthScaleRange = new Vector2(0.85f, 1.35f);
        [SerializeField] Vector2 randomDepthScaleRange = new Vector2(0.8f, 1.25f);

        Vector3 baseScale;

        void Awake()
        {
            baseScale = transform.localScale;
        }

        void OnEnable()
        {
            if (!Hazards.Contains(this))
            {
                Hazards.Add(this);
            }
        }

        void Start()
        {
            RandomizePosition();
        }

        void OnDisable()
        {
            Hazards.Remove(this);
        }

        public static void RandomizeAll()
        {
            for (int i = 0; i < Hazards.Count; i++)
            {
                if (Hazards[i] != null)
                {
                    Hazards[i].RandomizePosition();
                }
            }
        }

        public void RandomizePosition()
        {
            if (!randomizeOnReset)
            {
                return;
            }

            Vector3 position = transform.position;
            position.x = Random.Range(randomXRange.x, randomXRange.y);
            position.z = Random.Range(randomZRange.x, randomZRange.y);
            transform.position = position;
            transform.rotation = Quaternion.Euler(0f, Random.Range(randomYawRange.x, randomYawRange.y), 0f);
            transform.localScale = new Vector3(
                baseScale.x * Random.Range(randomWidthScaleRange.x, randomWidthScaleRange.y),
                baseScale.y,
                baseScale.z * Random.Range(randomDepthScaleRange.x, randomDepthScaleRange.y));
        }

        void OnTriggerEnter(Collider other)
        {
            HomewardRunPlayer player = other.GetComponentInParent<HomewardRunPlayer>();
            if (player != null)
            {
                player.BeginFall(fallPush);
            }
        }
    }
}
