using UnityEngine;

namespace Kael
{
    /// <summary>
    /// Animación cuadro a cuadro de Kael según lo que hace:
    /// quieto (respira), caminando (4 cuadros), saltando, cayendo y disparando.
    /// Cambia el sprite del SpriteRenderer; el giro izquierda/derecha lo hace PlayerController.
    /// </summary>
    [RequireComponent(typeof(PlayerController))]
    public class PlayerAnimator : MonoBehaviour
    {
        public Sprite[] idle;
        public Sprite[] walk;
        public Sprite jump;
        public Sprite fall;
        public Sprite shoot;

        public float idleFps = 2f;
        public float walkFps = 10f;
        [Tooltip("Segundos que se mantiene la pose de disparo.")]
        public float shootPoseTime = 0.15f;

        PlayerController controller;
        PlayerShooter shooter;
        Rigidbody2D rb;
        SpriteRenderer sr;
        float timer;

        void Awake()
        {
            controller = GetComponent<PlayerController>();
            shooter = GetComponent<PlayerShooter>();
            rb = GetComponent<Rigidbody2D>();
            sr = GetComponentInChildren<SpriteRenderer>();
        }

        void Update()
        {
            if (sr == null || idle == null || idle.Length == 0) return;
            timer += Time.deltaTime;

            Sprite next;
            bool shooting = shooter != null && Time.time - shooter.LastShotTime < shootPoseTime && shoot != null;

            if (!controller.IsGrounded)
                next = rb.velocity.y > 0.1f ? (jump != null ? jump : idle[0]) : (fall != null ? fall : idle[0]);
            else if (shooting)
                next = shoot;
            else if (Mathf.Abs(rb.velocity.x) > 0.3f && walk != null && walk.Length > 0)
                next = walk[(int)(timer * walkFps) % walk.Length];
            else
                next = idle[(int)(timer * idleFps) % idle.Length];

            if (sr.sprite != next) sr.sprite = next;
        }
    }
}
