using UnityEngine;

namespace Lab8
{
    /// <summary>
    /// labs/lab8.pdf, п. 8: масштабирование куба через transform.localScale.
    /// Сначала приращение по оси X, затем (второй этап задания) по вертикальной оси Y.
    /// Расширяющийся куб раздвигает сферы вокруг себя.
    /// </summary>
    public class ScriptScale : MonoBehaviour
    {
        public float growX = 1.2f; // приращение масштаба по оси X, 1/с
        public float growY = 0.8f; // приращение масштаба по оси Y, 1/с

        private void Update()
        {
            Vector3 scale = transform.localScale;
            // масштабирование по оси X через transform.localScale и Vector3 с приращением по X
            scale += new Vector3(growX, 0f, 0f) * Time.deltaTime;
            // затем масштабирование по вертикальной оси Y
            scale += new Vector3(0f, growY, 0f) * Time.deltaTime;
            transform.localScale = scale;
        }
    }
}
