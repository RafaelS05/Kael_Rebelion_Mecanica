using UnityEngine;

namespace Kael
{
    /// <summary>
    /// Robot Mecánico: antiguo robot de la línea de producción. Patrulla y, cuando Kael está cerca,
    /// se detiene, levanta los brazos (anticipación) y golpea de cerca. Aguanta varios disparos.
    /// </summary>
    public class EnemyBrawler : EnemyBase
    {
        public float speed = 1.4f;
        public float attackRange = 1.7f;
        public float verticalTolerance = 1.1f;
        public float windupTime = 0.45f;
        public float punchTime = 0.25f;
        public float cooldown = 1.1f;
        public int damage = 1;
        public Vector2 hitBox = new Vector2(1.3f, 1.1f);
        public GameObject impactEffect;

        enum State { Walk, Windup, Punch, Cooldown }
        State state = State.Walk;
        float stateEnd;

        void FixedUpdate()
        {
            if (health.IsDead) return;

            switch (state)
            {
                case State.Walk:
                    bool inRange = PlayerAlive && HorizontalDistanceToPlayer < attackRange && VerticalDistanceToPlayer < verticalTolerance;
                    if (inRange)
                    {
                        SetFacing(DirectionToPlayer);
                        rb.velocity = new Vector2(0f, rb.velocity.y);
                        Enter(State.Windup, windupTime);
                        Pose("levantar");
                        break;
                    }
                    if (WallAhead() || !GroundAhead()) SetFacing(-facing);
                    rb.velocity = new Vector2(facing * speed, rb.velocity.y);
                    break;

                case State.Windup:
                    rb.velocity = new Vector2(0f, rb.velocity.y);
                    if (Time.time >= stateEnd) Punch();
                    break;

                case State.Punch:
                    rb.velocity = new Vector2(0f, rb.velocity.y);
                    if (Time.time >= stateEnd) { Unpose(); Enter(State.Cooldown, cooldown); }
                    break;

                case State.Cooldown:
                    rb.velocity = new Vector2(0f, rb.velocity.y);
                    if (Time.time >= stateEnd) Enter(State.Walk, 0f);
                    break;
            }
        }

        void Punch()
        {
            Enter(State.Punch, punchTime);
            Pose("golpe");
            Bounds b = col.bounds;
            Vector2 center = new Vector2(b.center.x + facing * (b.extents.x + hitBox.x * 0.4f), b.center.y);
            foreach (Collider2D c in Physics2D.OverlapBoxAll(center, hitBox, 0f))
            {
                Health h = c.GetComponentInParent<Health>();
                if (h != null && h.team == Team.Player) h.TakeDamage(damage, transform.position);
            }
            if (impactEffect != null)
            {
                GameObject fx = Instantiate(impactEffect, new Vector3(center.x, center.y, 0f), Quaternion.identity);
                SpriteRenderer fsr = fx.GetComponent<SpriteRenderer>();
                if (fsr != null) fsr.flipX = facing < 0;
            }
            AudioManager.Play(Sfx.EnemyHit);
        }

        void Enter(State s, float duration)
        {
            state = s;
            stateEnd = Time.time + duration;
        }
    }
}
