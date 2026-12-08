using System;

namespace Kael
{
    /// <summary>
    /// Eventos comunes de todos los jefes (Oxibot Gigante y MegaBot).
    /// El HUD los escucha para mostrar u ocultar la barra de vida del jefe.
    /// </summary>
    public static class BossEvents
    {
        public static event Action<string, Health> OnActivated;
        public static event Action<Health> OnDefeated;

        public static void Activated(string bossName, Health health) => OnActivated?.Invoke(bossName, health);
        public static void Defeated(Health health) => OnDefeated?.Invoke(health);
    }
}
