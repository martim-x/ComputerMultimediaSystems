using UnityEngine;

namespace Lab8
{
    /// <summary>
    /// labs/lab8.pdf, п. 6: вращение вокруг двух осей X и Z одновременно через
    /// свойство eulerAngles. Итоговая ориентация зависит от последовательности
    /// предыдущих поворотов: эйлеровы углы складываются покомпонентно, а
    /// Quaternion.Euler применяет компоненты в жёстко фиксированном порядке
    /// (Z, затем X, затем Y) — меняя последовательность осей, меняется результат.
    /// </summary>
    public class Rotation_Euler : MonoBehaviour
    {
        public float degreesX = 60f; // град/с вокруг X
        public float degreesZ = 40f; // град/с вокруг Z

        private void Update()
        {
            Vector3 euler = transform.eulerAngles;
            euler.x += degreesX * Time.deltaTime;
            euler.z += degreesZ * Time.deltaTime;
            // установка eulerAngles даёт ориентацию Rx(x) * Rz(z) —
            // порядок применения поворотов зафиксирован внутри Euler
            transform.eulerAngles = euler;
        }
    }
}
