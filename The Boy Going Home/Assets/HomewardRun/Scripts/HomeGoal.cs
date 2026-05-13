using UnityEngine;

namespace HomewardRun
{
    public class HomeGoal : MonoBehaviour
    {
        [SerializeField] ParticleSystem celebrationParticles;
        bool triggered;

        void OnTriggerEnter(Collider other)
        {
            HomewardRunPlayer player = other.GetComponentInParent<HomewardRunPlayer>();
            if (player != null && !triggered)
            {
                triggered = true;
                player.CelebrateHome();
                if (celebrationParticles != null)
                {
                    celebrationParticles.Play(true);
                }
            }
        }
    }
}
