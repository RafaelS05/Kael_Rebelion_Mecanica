using UnityEngine;

namespace Kael
{
    /// <summary>
    /// Animación de enemigos grandes y jefes: alterna los cuadros de caminar mientras se mueven
    /// y muestra una pose fija cuando el script del enemigo la pide (anticipar un ataque, golpe, aturdido…).
    /// </summary>
    public class SpritePoser : MonoBehaviour
    {
        public Sprite[] walk;
        public float walkFps = 6f;
        [Tooltip("Anima siempre (para voladores movidos sin velocidad física, como el Robot Cazador).")]
        public bool alwaysAnimate = false;
        [Tooltip("Nombres de las poses, en el mismo orden que poseSprites.")]
        public string[] poseNames;
        public Sprite[] poseSprites;

        SpriteRenderer sr;
        Rigidbody2D rb;
        Sprite pose;
        float timer;

        void Awake()
        {
            sr = GetComponentInChildren<SpriteRenderer>();
            rb = GetComponent<Rigidbody2D>();
        }

        public void SetPose(string name)
        {
            pose = null;
            if (poseNames == null || poseSprites == null) return;
            for (int i = 0; i < poseNames.Length && i < poseSprites.Length; i++)
                if (poseNames[i] == name) { pose = poseSprites[i]; return; }
        }

        public void ClearPose() => pose = null;

        void Update()
        {
            if (sr == null) return;
            Sprite next;
            if (pose != null) next = pose;
            else if (walk != null && walk.Length > 0)
            {
                bool moving = alwaysAnimate || (rb != null && rb.velocity.sqrMagnitude > 0.04f);
                if (moving) timer += Time.deltaTime;
                next = moving ? walk[(int)(timer * walkFps) % walk.Length] : walk[0];
            }
            else return;
            if (sr.sprite != next) sr.sprite = next;
        }
    }
}
