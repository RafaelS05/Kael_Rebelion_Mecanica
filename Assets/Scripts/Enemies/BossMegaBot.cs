using System.Collections;
using UnityEngine;

namespace Kael
{
    /// <summary>
    /// MegaBot (jefe final). Más vida y ataques más variados que Oxibot Gigante:
    ///   Caminar → Combo de brazos (2 embestidas cortas) → Descargas de energía que caen del techo
    ///   → Rayo del núcleo (3 esferas en abanico) → Pausa breve (ventana para atacar) → repetir.
    /// Fase 2 (vida ≤ 50 %): se vuelve más agresivo, más rápido y hace 3 embestidas en el combo.
    /// Al ser derrotado, Kael completa el nivel.
    /// </summary>
    public class BossMegaBot : EnemyBase
    {
        public string bossName = "MegaBot";
        public float activationDistance = 15f;

        [Header("Caminar")]
        public float walkSpeed = 2.5f;
        public float walkTime = 1.2f;

        [Header("Combo de brazos")]
        public float dashTelegraph = 0.4f;
        public float dashSpeed = 12f;
        public float dashTime = 0.35f;
        public Color dashColor = new Color(1f, 0.55f, 0.25f);

        [Header("Descargas de energía")]
        public Projectile boltPrefab;
        public int boltsPerWave = 5;
        public float boltSpread = 9f;
        public float boltSpeed = 8f;
        public Color coreColor = new Color(0.45f, 1f, 1f);

        [Header("Rayo del núcleo")]
        public Projectile orbPrefab;
        public float orbSpeed = 9f;

        [Header("Pausa")]
        public float restTime = 1.1f;
        public Color restColor = new Color(0.6f, 0.65f, 0.8f);

        public Health Health => health;
        public bool IsActive { get; private set; }

        Color normalColor = Color.white;
        float speedMultiplier = 1f;
        int combo = 2;
        float desiredVX;
        bool phaseTwo;
        CameraFollow cameraFollow;

        protected override void Start()
        {
            base.Start();
            if (sr != null) normalColor = sr.color;
            health.OnDeath += HandleDeath;
            health.OnHealthChanged += (cur, max) =>
            {
                if (!phaseTwo && cur <= max / 2)
                {
                    phaseTwo = true;
                    speedMultiplier = 1.35f;
                    combo = 3;
                    Debug.Log("[Boss] " + bossName + " entra en fase 2.");
                    if (cameraFollow != null) cameraFollow.Shake(0.3f, 0.2f);
                }
            };
            if (Camera.main != null) cameraFollow = Camera.main.GetComponent<CameraFollow>();
        }

        void Update()
        {
            if (!IsActive && !health.IsDead && PlayerAlive && HorizontalDistanceToPlayer < activationDistance)
            {
                IsActive = true;
                Debug.Log("[Boss] " + bossName + " se activó.");
                BossEvents.Activated(bossName, health);
                StartCoroutine(Pattern());
            }
        }

        void FixedUpdate()
        {
            if (health.IsDead) return;
            rb.velocity = new Vector2(desiredVX, rb.velocity.y);
        }

        IEnumerator Pattern()
        {
            while (!health.IsDead)
            {
                // 1) Caminar hacia Kael
                float end = Time.time + walkTime;
                while (Time.time < end)
                {
                    SetFacing(DirectionToPlayer);
                    desiredVX = WallAhead() ? 0f : facing * walkSpeed * speedMultiplier;
                    yield return null;
                }
                desiredVX = 0f;

                // 2) Combo de brazos: embestidas cortas seguidas
                for (int i = 0; i < combo; i++)
                {
                    SetFacing(DirectionToPlayer);
                    Tint(dashColor);
                    yield return new WaitForSeconds(dashTelegraph / speedMultiplier);
                    Tint(normalColor);
                    end = Time.time + dashTime;
                    while (Time.time < end && !WallAhead())
                    {
                        desiredVX = facing * dashSpeed * speedMultiplier;
                        yield return null;
                    }
                    desiredVX = 0f;
                    if (cameraFollow != null) cameraFollow.Shake(0.1f, 0.12f);
                    yield return new WaitForSeconds(0.15f);
                }

                // 3) Descargas de energía desde el techo (avisa iluminando el núcleo)
                Tint(coreColor);
                Pose("nucleo");
                yield return new WaitForSeconds(0.7f / speedMultiplier);
                Tint(normalColor);
                Unpose();
                int waves = phaseTwo ? 3 : 2;
                for (int w = 0; w < waves; w++)
                {
                    RainBolts();
                    yield return new WaitForSeconds(0.6f);
                }

                // 4) Rayo del núcleo: tres esferas en abanico
                SetFacing(DirectionToPlayer);
                Tint(coreColor);
                Pose("nucleo");
                yield return new WaitForSeconds(0.5f / speedMultiplier);
                FireOrbs();
                Unpose();
                Tint(normalColor);

                // 5) Pausa breve: ventana para atacar
                Tint(restColor);
                yield return new WaitForSeconds(restTime / speedMultiplier);
                Tint(normalColor);
            }
        }

        void RainBolts()
        {
            if (boltPrefab == null || !PlayerAlive) return;
            AudioManager.Play(Sfx.Shoot);
            float cx = player.position.x;
            RaycastHit2D up = Physics2D.Raycast(player.position, Vector2.up, 25f, groundLayer);
            float y = up.collider != null ? up.point.y - 0.6f : player.position.y + 10f;
            for (int i = 0; i < boltsPerWave; i++)
            {
                // Siempre una descarga cerca de Kael y el resto repartidas, con huecos para esquivar
                float x = i == 0 ? cx + Random.Range(-0.5f, 0.5f) : cx + Random.Range(-boltSpread, boltSpread);
                Projectile p = Instantiate(boltPrefab, new Vector3(x, y, 0f), Quaternion.identity);
                p.Launch(Team.Enemy, Vector2.down, boltSpeed, 1, coreColor);
            }
        }

        void FireOrbs()
        {
            if (orbPrefab == null) return;
            AudioManager.Play(Sfx.Shoot);
            Bounds b = col.bounds;
            Vector3 origin = new Vector3(b.center.x + facing * (b.extents.x + 0.4f), b.center.y, 0f);
            float[] angles = { 0f, 0.3f, -0.15f };
            foreach (float a in angles)
            {
                Projectile p = Instantiate(orbPrefab, origin, Quaternion.identity);
                p.transform.localScale = Vector3.one * 2f;
                p.Launch(Team.Enemy, new Vector2(facing, a), orbSpeed, 1, coreColor);
            }
        }

        void Tint(Color c)
        {
            if (sr != null) health.SetBaseColor(sr, c);
        }

        void HandleDeath()
        {
            StopAllCoroutines();
            desiredVX = 0f;
            Debug.Log("[Boss] " + bossName + " derrotado. ¡Nivel completado!");
            DamageOnContact dmg = GetComponent<DamageOnContact>();
            if (dmg != null) dmg.enabled = false;
            if (cameraFollow != null) cameraFollow.Shake(0.6f, 0.35f);
            BossEvents.Defeated(health);
            if (GameManager.Instance != null) GameManager.Instance.Win();
            Destroy(gameObject, 0.05f);
        }
    }
}
