using UnityEngine;

namespace HomewardRun
{
    public class HomewardWeatherDirector : MonoBehaviour
    {
        [SerializeField] Light sun;
        [SerializeField] Camera sceneCamera;
        [SerializeField] ParticleSystem fogSheets;
        [SerializeField] ParticleSystem driftingLeaves;
        [SerializeField] ParticleSystem lowMist;
        [SerializeField] ParticleSystem rainStreaks;
        [SerializeField] Renderer[] moodTintedRenderers;
        [SerializeField] Light homeLight;
        [SerializeField] Color clearFog = new Color(0.62f, 0.78f, 0.9f);
        [SerializeField] Color duskFog = new Color(0.66f, 0.48f, 0.52f);
        [SerializeField] Color nightFog = new Color(0.11f, 0.15f, 0.2f);
        [SerializeField] float cycleSeconds = 58f;

        float timer;
        float gustSeed;

        public static float FogSeverity { get; private set; }
        public static float StormSeverity { get; private set; }
        public static float GustSideForce { get; private set; }

        void Start()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            gustSeed = Random.value * 99f;
        }

        void Update()
        {
            timer += Time.deltaTime;
            float t = Mathf.Repeat(timer / Mathf.Max(1f, cycleSeconds), 1f);
            float dusk = Bell(t, 0.28f, 0.58f);
            float night = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.48f, 0.76f, t));
            float dawn = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.86f, 1f, t));
            night *= 1f - dawn;
            float stormWindow = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.34f, 0.53f, t));
            stormWindow *= 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.82f, 0.98f, t));
            float gust = Mathf.PerlinNoise(gustSeed, Time.time * 0.13f);
            float storm = Mathf.Clamp01(stormWindow * Mathf.Lerp(0.45f, 1.15f, gust));
            FogSeverity = Mathf.Clamp01(Mathf.Max(storm, night * 0.68f));
            StormSeverity = storm;
            GustSideForce = Mathf.Lerp(-0.65f, 0.65f, Mathf.PerlinNoise(gustSeed + 12.4f, Time.time * 0.24f)) * storm;

            Color skyDay = new Color(0.54f, 0.74f, 0.95f);
            Color skyDusk = new Color(0.85f, 0.58f, 0.48f);
            Color skyNight = new Color(0.09f, 0.13f, 0.19f);
            Color sky = Color.Lerp(Color.Lerp(skyDay, skyDusk, dusk), skyNight, night);

            RenderSettings.fogDensity = Mathf.Lerp(0.014f, 0.16f, storm) + night * 0.035f;
            RenderSettings.fogColor = Color.Lerp(Color.Lerp(clearFog, duskFog, dusk), nightFog, Mathf.Max(night, storm * 0.55f));
            RenderSettings.ambientLight = Color.Lerp(new Color(0.58f, 0.64f, 0.7f), new Color(0.07f, 0.09f, 0.13f), Mathf.Max(night, storm * 0.45f));

            if (sceneCamera != null)
            {
                sceneCamera.backgroundColor = sky;
            }

            if (sun != null)
            {
                sun.color = Color.Lerp(new Color(1f, 0.86f, 0.62f), new Color(0.42f, 0.55f, 0.75f), Mathf.Max(night, storm * 0.65f));
                sun.intensity = Mathf.Lerp(1.25f, 0.12f, Mathf.Max(night, storm * 0.75f));
                sun.transform.rotation = Quaternion.Euler(Mathf.Lerp(38f, 8f, night), Mathf.Lerp(-32f, -92f, t), 0f);
            }

            if (homeLight != null)
            {
                homeLight.intensity = Mathf.Lerp(1.8f, 5.2f, Mathf.Max(night, storm * 0.55f));
                homeLight.range = Mathf.Lerp(7f, 13f, night);
            }

            SetEmission(fogSheets, Mathf.Lerp(4f, 54f, storm));
            SetEmission(lowMist, Mathf.Lerp(7f, 46f, Mathf.Max(storm, night * 0.75f)));
            SetEmission(driftingLeaves, Mathf.Lerp(2f, 28f, storm));
            SetEmission(rainStreaks, Mathf.Lerp(0f, 72f, Mathf.SmoothStep(0f, 1f, storm)));
            SetParticleColor(fogSheets, Color.Lerp(new Color(0.9f, 0.96f, 1f, 0.18f), new Color(0.6f, 0.68f, 0.76f, 0.36f), Mathf.Max(storm, night)));
            SetParticleColor(lowMist, Color.Lerp(new Color(0.8f, 0.9f, 1f, 0.13f), new Color(0.5f, 0.58f, 0.66f, 0.32f), Mathf.Max(storm, night)));
            SetParticleColor(rainStreaks, Color.Lerp(new Color(0.82f, 0.9f, 1f, 0.12f), new Color(0.62f, 0.76f, 0.92f, 0.28f), storm));

            if (moodTintedRenderers != null)
            {
                Color tint = Color.Lerp(Color.white, new Color(0.58f, 0.68f, 0.82f), Mathf.Max(storm * 0.7f, night * 0.85f));
                for (int i = 0; i < moodTintedRenderers.Length; i++)
                {
                    if (moodTintedRenderers[i] != null)
                    {
                        moodTintedRenderers[i].sharedMaterial.color = tint;
                    }
                }
            }
        }

        static void SetEmission(ParticleSystem particles, float rate)
        {
            if (particles == null)
            {
                return;
            }

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = rate;
        }

        static void SetParticleColor(ParticleSystem particles, Color color)
        {
            if (particles == null)
            {
                return;
            }

            ParticleSystem.MainModule main = particles.main;
            main.startColor = color;
        }

        static float Bell(float t, float start, float end)
        {
            float enter = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(start, (start + end) * 0.5f, t));
            float exit = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp((start + end) * 0.5f, end, t));
            return enter * exit;
        }
    }
}
