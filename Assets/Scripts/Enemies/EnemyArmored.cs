using UnityEngine;

namespace Kael
{
    /// <summary>
    /// Robot Blindado (segunda zona): avanza lento, aguanta muchos disparos y,
    /// cuando Kael está enfrente, carga su cañón (brilla) y lanza una ráfaga de energía.
    /// </summary>
    public class EnemyArmored : EnemyBase
    {
        public float speed = 0.9f;
        public float detectRange = 9f;
        public float verticalTolerance = 1.5f;
        public float chargeTime = 0.8f;
        public float cooldown = 1.8f;
        public Projectile blastPrefab;
        public float blastSpeed = 9f;
        public Color chargeColor = new Color(1f, 0.55f, 0.3f);
        public Color blastColor = new Color(1f, 0.6f, 0.25f);

        Color normalColor = Color.white;
        float chargeEnd = -1f;
        float nextShot;

        protected override void Start()
        {
            base.Start();
            if (sr != null) normalColor = sr.color;
        }

        void FixedUpdate()
        {
            if (health.IsDead) return;

            bool playerInFront = PlayerAlive && HorizontalDistanceToPlayer < detectRange && VerticalDistanceToPlayer < verticalTolerance;

            if (chargeEnd > 0f)
            {
                rb.velocity = new Vector2(0f, rb.velocity.y);
                if (Time.time >= chargeEnd) Fire();
                return;
            }

            if (playerInFront)
            {
                SetFacing(DirectionToPlayer);
                if (Time.time >= nextShot)
                {
                    chargeEnd = Time.time + chargeTime;
                    health.SetBaseColor(sr, chargeColor);
                    Pose("cargar");
                    rb.velocity = new Vector2(0f, rb.velocity.y);
                    return;
                }
            }
            else if (WallAhead() || !GroundAhead())
            {
                SetFacing(-facing);
            }

            rb.velocity = new Vector2(facing * speed, rb.velocity.y);
        }

        void Fire()
        {
            chargeEnd = -1f;
            nextShot = Time.time + cooldown;
            health.SetBaseColor(sr, normalColor);
            Unpose();
            if (blastPrefab == null) return;
            Bounds b = col.bounds;
            Vector3 pos = new Vector3(b.center.x + facing * (b.extents.x + 0.3f), b.center.y + 0.1f, 0f);
            Projectile p = Instantiate(blastPrefab, pos, Quaternion.identity);
            p.transform.localScale = Vector3.one * 1.8f;
            p.Launch(Team.Enemy, new Vector2(facing, 0f), blastSpeed, 1, blastColor);
            AudioManager.Play(Sfx.Shoot);
        }
    }
}
