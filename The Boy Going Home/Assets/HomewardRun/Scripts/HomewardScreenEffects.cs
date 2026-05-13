using UnityEngine;

namespace HomewardRun
{
    public class HomewardScreenEffects : MonoBehaviour
    {
        static HomewardScreenEffects instance;

        Texture2D pixel;
        float fallFlash;
        float celebrateFlash;
        float seed;

        void Awake()
        {
            instance = this;
            pixel = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            pixel.SetPixel(0, 0, Color.white);
            pixel.Apply();
            seed = Random.value * 100f;
        }

        void Update()
        {
            fallFlash = Mathf.MoveTowards(fallFlash, 0f, Time.deltaTime * 0.85f);
            celebrateFlash = Mathf.MoveTowards(celebrateFlash, 0f, Time.deltaTime * 0.55f);
        }

        public static void PulseFall()
        {
            if (instance != null)
            {
                instance.fallFlash = 1f;
            }
        }

        public static void PulseCelebrate()
        {
            if (instance != null)
            {
                instance.celebrateFlash = 1f;
            }
        }

        void OnGUI()
        {
            if (pixel == null)
            {
                return;
            }

            if (fallFlash > 0.001f)
            {
                DrawFallTear();
            }

            if (celebrateFlash > 0.001f)
            {
                DrawCelebrationGlow();
            }
        }

        void DrawFallTear()
        {
            float w = Screen.width;
            float h = Screen.height;
            GUI.color = new Color(0.05f, 0.02f, 0.025f, 0.34f * fallFlash);
            GUI.DrawTexture(new Rect(0f, 0f, w, h), pixel);

            for (int i = 0; i < 7; i++)
            {
                float n = Mathf.PerlinNoise(seed + i * 1.7f, Time.time * 2.4f);
                float x = Mathf.Lerp(-w * 0.1f, w * 0.85f, i / 6f);
                float y = Mathf.Lerp(h * 0.12f, h * 0.78f, n);
                float length = Mathf.Lerp(w * 0.18f, w * 0.48f, 1f - Mathf.Abs(0.5f - n));
                float thickness = Mathf.Lerp(5f, 18f, fallFlash);
                float angle = Mathf.Lerp(-32f, 28f, n);

                Matrix4x4 old = GUI.matrix;
                GUIUtility.RotateAroundPivot(angle, new Vector2(x, y));
                GUI.color = new Color(0.02f, 0.015f, 0.02f, 0.42f * fallFlash);
                GUI.DrawTexture(new Rect(x, y, length, thickness), pixel);
                GUI.color = new Color(0.72f, 0.82f, 1f, 0.17f * fallFlash);
                GUI.DrawTexture(new Rect(x, y - 2f, length * 0.78f, 2f), pixel);
                GUI.matrix = old;
            }
        }

        void DrawCelebrationGlow()
        {
            float w = Screen.width;
            float h = Screen.height;
            GUI.color = new Color(1f, 0.72f, 0.28f, 0.14f * celebrateFlash);
            GUI.DrawTexture(new Rect(0f, 0f, w, h), pixel);
        }
    }
}
