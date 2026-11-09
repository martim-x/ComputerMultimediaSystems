using UnityEngine;

namespace Lab8
{
    /// <summary>
    /// labs/lab8.pdf, п. 2–3: перемещение куба через transform.position.
    /// Update(): transform.position += new Vector3(x, y, z) * Time.deltaTime.
    /// Скорости — публичные поля, видны в Inspector.
    /// speedX = 5 подобрано так, что куб уходит за край экрана примерно за 2 секунды
    /// (камера сцены на расстоянии 10 м, FOV 60, аспект 16:9).
    /// Дополнительно добавлено движение по Y (вверх) и Z (к камере) с другими
    /// скоростями и направлениями.
    /// </summary>
    public class ScriptPosition : MonoBehaviour
    {
        public float speedX = 5f;   // вправо — уводит куб за край экрана примерно за 2 с
        public float speedY = 1.5f; // вверх — другая скорость и направление
        public float speedZ = -1f;  // к камере — третья ось, своё направление

        private void Update()
        {
            // перемещение по осям X, Y и Z с разными скоростями и направлениями
            transform.position += new Vector3(speedX, speedY, speedZ) * Time.deltaTime;
        }
    }
}
