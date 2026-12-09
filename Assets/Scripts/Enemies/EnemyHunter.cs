using UnityEngine;

namespace Kael
{
    /// <summary>
    /// Robot Cazador: antiguo dron de vigilancia. Vuela detrás de Kael, se detiene en el aire
    /// (el ojo se pone rojo: fija el objetivo) y embiste hacia donde estaba Kael dejando una estela.
    /// Usa Rigidbody2D Kinematic (no le afecta la gravedad).
    /// </summary>
    public class EnemyHunter : EnemyBase
    {
        public float detectRange = 9f;
        public float followSpeed = 3.2f;
        public Vector2 followOffset = new Vector2(2.8f, 2.2f);
        public float attackCooldown = 2.2f;
        public float lockTime = 0.5f;
        public float dashSpeed = 10f;
        public float maxDashTime = 0.7f;

        enum State { Idle, Follow, Lock, Dash }
        State state = State.Idle;
        float stateEnd;
        float nextAttack;
        Vector2 dashDir;
        float nextGhost;
        Vector2 home;

        protected override void Start()
        {
            base.Start();
            home = rb.position;
        }

        void FixedUpdate()
        {
            if (health.IsDead) return;
            Vector2 pos = rb.position;

            switch (state)
            {
                case State.Idle:
                    rb.MovePosition(home + new Vector2(0f, Mathf.Sin(Time.time * 3f) * 0.2f));
                    if (PlayerAlive && Vector2.Distance(pos, player.position) < detectRange)
                    {
                        state = State.Follow;
                        nextAttack = Time.time + 1f;
                    }
                    break;

                case State.Follow:
                    if (!PlayerAlive) { state = State.Idle; break; }
                    int side = player.position.x < pos.x ? 1 : -1; // se queda detrás/encima de Kael
                    Vector2 target = (Vector2)player.position + new Vector2(side * followOffset.x, followOffset.y);
                    rb.MovePosition(Vector2.MoveTowards(pos, target, followSpeed * Time.fixedDeltaTime));
                    SetFacing(DirectionToPlayer);
                    if (Time.time >= nextAttack)
                    {
                        state = State.Lock;
                        stateEnd = Time.time + lockTime;
                        Pose("fijar");
                    }
                    break;

                case State.Lock:
                    if (Time.time >= stateEnd && PlayerAlive)
                    {
                        dashDir = ((Vector2)player.position - pos).normalized;
                        state = State.Dash;
                        stateEnd = Time.time + maxDashTime;
                        Unpose();
                    }
                    break;

                case State.Dash:
                    rb.MovePosition(pos + dashDir * dashSpeed * Time.fixedDeltaTime);
                    if (Time.time >= nextGhost) { SpawnGhost(); nextGhost = Time.time + 0.05f; }
                    if (Time.time >= stateEnd)
                    {
                        state = State.Follow;
                        nextAttack = Time.time + attackCooldown;
                    }
                    break;
            }
        }

        /// <summary>Estela de movimiento: copia semitransparente del sprite que se desvanece.</summary>
        void SpawnGhost()
        {
            if (sr == null) return;
            var g = new GameObject("Estela");
            g.transform.position = transform.position;
            g.transform.localScale = transform.localScale;
            var gsr = g.AddComponent<SpriteRenderer>();
            gsr.sprite = sr.sprite;
            gsr.flipX = sr.flipX;
            gsr.sortingOrder = sr.sortingOrder - 1;
            gsr.color = new Color(1f, 0.4f, 0.4f, 0.5f);
            g.AddComponent<EffectAnimator>().singleFrameDuration = 0.2f;
        }
    }
}
