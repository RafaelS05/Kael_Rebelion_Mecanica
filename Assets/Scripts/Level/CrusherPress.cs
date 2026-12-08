using UnityEngine;

namespace Kael
{
    /// <summary>
    /// Prensa trituradora de la segunda zona (peligro mecánico del GDD).
    /// Cuelga del techo, tiembla para avisar, cae de golpe hasta el suelo, espera y sube despacio.
    /// Si atrapa a Kael le hace daño y lo empuja (DamageOnContact).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class CrusherPress : MonoBehaviour
    {
        enum State { Up, Warning, Falling, Down, Rising }

        public LayerMask groundLayer;
        [Tooltip("Desfase inicial para que no todas las prensas caigan al mismo tiempo.")]
        public float startDelay = 0f;
        public float waitUp = 1.4f;
        public float warningTime = 0.45f;
        public float fallSpeed = 22f;
        public float waitDown = 0.5f;
        public float riseSpeed = 3f;
        [Tooltip("Hijo con el sprite del pistón (se estira desde el techo hasta la cabeza).")]
        public SpriteRenderer shaft;

        Rigidbody2D rb;
        Vector2 topPos, bottomPos;
        State state = State.Up;
        float stateEnd;
        float halfHeight = 0.5f;
        CameraFollow cameraFollow;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            BoxCollider2D box = GetComponent<BoxCollider2D>();
            if (box != null) halfHeight = box.size.y * 0.5f * Mathf.Abs(transform.lossyScale.y);
        }

        void Start()
        {
            topPos = rb.position;
            // Busca el suelo debajo para saber hasta dónde cae
            RaycastHit2D hit = Physics2D.Raycast(topPos + Vector2.down * (halfHeight + 0.05f), Vector2.down, 30f, groundLayer);
            bottomPos = hit.collider != null ? new Vector2(topPos.x, hit.point.y + halfHeight) : topPos + Vector2.down * 10f;
            stateEnd = Time.time + waitUp + startDelay;
            if (Camera.main != null) cameraFollow = Camera.main.GetComponent<CameraFollow>();
        }

        void FixedUpdate()
        {
            Vector2 pos = rb.position;
            switch (state)
            {
                case State.Up:
                    if (Time.time >= stateEnd) { state = State.Warning; stateEnd = Time.time + warningTime; }
                    break;

                case State.Warning: // tiembla para avisar
                    rb.MovePosition(topPos + new Vector2(Mathf.Sin(Time.time * 60f) * 0.05f, 0f));
                    if (Time.time >= stateEnd) state = State.Falling;
                    break;

                case State.Falling:
                    pos = Vector2.MoveTowards(pos, bottomPos, fallSpeed * Time.fixedDeltaTime);
                    rb.MovePosition(pos);
                    if (Vector2.Distance(pos, bottomPos) < 0.01f)
                    {
                        state = State.Down;
                        stateEnd = Time.time + waitDown;
                        AudioManager.Play(Sfx.BossSlam);
                        if (cameraFollow != null && IsVisible()) cameraFollow.Shake(0.12f, 0.1f);
                    }
                    break;

                case State.Down:
                    if (Time.time >= stateEnd) state = State.Rising;
                    break;

                case State.Rising:
                    pos = Vector2.MoveTowards(pos, topPos, riseSpeed * Time.fixedDeltaTime);
                    rb.MovePosition(pos);
                    if (Vector2.Distance(pos, topPos) < 0.01f) { state = State.Up; stateEnd = Time.time + waitUp; }
                    break;
            }
        }

        void LateUpdate()
        {
            if (shaft == null) return;
            // El pistón va desde la parte de arriba de la cabeza hasta el techo
            float top = topPos.y + halfHeight + 0.6f;
            float headTop = transform.position.y + halfHeight;
            float len = Mathf.Max(0.1f, top - headTop);
            shaft.size = new Vector2(shaft.size.x, len);
            shaft.transform.position = new Vector3(transform.position.x, headTop + len * 0.5f, 0f);
        }

        bool IsVisible()
        {
            Camera cam = Camera.main;
            if (cam == null) return false;
            Vector3 v = cam.WorldToViewportPoint(transform.position);
            return v.x > -0.1f && v.x < 1.1f;
        }
    }
}
