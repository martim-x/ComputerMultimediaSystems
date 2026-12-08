using UnityEngine;

namespace Lab8
{
    /// <summary>
    /// labs/lab8.pdf, п. 8: масштабирование куба через transform.localScale.
    /// Сначала приращение по оси X, затем (второй этап задания) по вертикальной оси Y.
    /// Расширяющийся куб раздвигает сферы вокруг себя.
    ///
    /// Важно для физики: куб должен быть кинематическим телом, иначе PhysX не учитывает
    /// изменение трансформа у динамического тела и сферы не толкаются. Плюс каждая сфера
    /// будится каждый кадр: спящее тело не реагирует на «вползание» чужого коллайдера.
    /// </summary>
    public class ScriptScale : MonoBehaviour
    {
        public float growX = 1.2f; // приращение масштаба по оси X, 1/с
        public float growY = 0.8f; // приращение масштаба по оси Y, 1/с

        [Tooltip("Тела, которые расталкивает растущий куб (заполняется в сцене)")]
        public Rigidbody[] pushers;

        private void Start()
        {
            if (pushers == null || pushers.Length == 0)
            {
                var found = new System.Collections.Generic.List<Rigidbody>();
                foreach (Rigidbody body in FindObjectsByType<Rigidbody>(FindObjectsSortMode.None))
                {
                    if (body.gameObject != gameObject)
                    {
                        found.Add(body);
                    }
                }

                pushers = found.ToArray();
            }

            Rigidbody self = GetComponent<Rigidbody>();
            if (self != null)
            {
                // динамическое тело нельзя двигать через transform — PhysX такое движение не учитывает
                self.isKinematic = true;
            }
        }

        private void Update()
        {
            Vector3 scale = transform.localScale;
            // масштабирование по оси X через transform.localScale и Vector3 с приращением по X
            scale += new Vector3(growX, 0f, 0f) * Time.deltaTime;
            // затем масштабирование по вертикальной оси Y
            scale += new Vector3(0f, growY, 0f) * Time.deltaTime;
            transform.localScale = scale;

            if (pushers != null)
            {
                foreach (Rigidbody body in pushers)
                {
                    if (body != null && body.IsSleeping())
                    {
                        body.WakeUp();
                    }
                }
            }
        }
    }
}
