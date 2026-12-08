using UnityEngine;

namespace Kael
{
    /// <summary>
    /// Animación sencilla en bucle para enemigos (patas de Chatarra, hélices de Electabot, chispas de Voltio).
    /// Si onlyWhenMoving está activo, se queda en el primer cuadro cuando el enemigo está quieto.
    /// </summary>
    public class LoopAnimator : MonoBehaviour
    {
        public Sprite[] frames;
        public float fps = 6f;
        public bool onlyWhenMoving = false;

        SpriteRenderer sr;
        Rigidbody2D rb;
        float timer;

        void Awake()
        {
            sr = GetComponentInChildren<SpriteRenderer>();
            rb = GetComponent<Rigidbody2D>();
        }

        void Update()
        {
            if (sr == null || frames == null || frames.Length == 0) return;
            bool moving = !onlyWhenMoving || (rb != null && Mathf.Abs(rb.velocity.x) > 0.05f);
            if (moving) timer += Time.deltaTime;
            Sprite next = moving ? frames[(int)(timer * fps) % frames.Length] : frames[0];
            if (sr.sprite != next) sr.sprite = next;
        }
    }
}
