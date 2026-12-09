using UnityEngine;

namespace Kael
{
    /// <summary>
    /// Efecto visual de un solo uso (explosión al destruir un enemigo, impacto de un golpe):
    /// reproduce sus cuadros una vez y se destruye.
    /// </summary>
    public class EffectAnimator : MonoBehaviour
    {
        public Sprite[] frames;
        public float fps = 12f;
        [Tooltip("Para efectos de un solo sprite: segundos que dura en pantalla.")]
        public float singleFrameDuration = 0.15f;

        SpriteRenderer sr;
        float start;

        void Awake()
        {
            sr = GetComponentInChildren<SpriteRenderer>();
            start = Time.time;
        }

        void Update()
        {
            float t = Time.time - start;
            if (frames == null || frames.Length <= 1)
            {
                if (sr != null) sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1f - t / singleFrameDuration);
                if (t >= singleFrameDuration) Destroy(gameObject);
                return;
            }
            int i = (int)(t * fps);
            if (i >= frames.Length) { Destroy(gameObject); return; }
            if (sr != null && sr.sprite != frames[i]) sr.sprite = frames[i];
        }
    }
}
