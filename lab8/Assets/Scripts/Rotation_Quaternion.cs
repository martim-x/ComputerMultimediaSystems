using UnityEngine;

namespace Lab8
{
    /// <summary>
    /// labs/lab8.pdf, п. 7: вращение вокруг двух осей X и Z одновременно и
    /// независимо через Quaternion. Два режима:
    /// TwoAxes — основной режим из задания (Vector3.right и Vector3.forward);
    /// ArbitraryAxis — вращение вокруг произвольной оси через Quaternion.AngleAxis
    /// с полной конструкцией 3D-вектора Vector3(x, y, z), где компоненты задают
    /// проекции оси на координатные оси (не угол поворота).
    /// </summary>
    public class Rotation_Quaternion : MonoBehaviour
    {
        public enum RotationMode
        {
            TwoAxes,        // вращение вокруг X и Z независимо
            ArbitraryAxis   // вращение вокруг произвольной оси Vector3(x, y, z)
        }

        public RotationMode mode = RotationMode.TwoAxes;

        public float degreesX = 60f; // град/с вокруг X (Vector3.right)
        public float degreesZ = 40f; // град/с вокруг Z (Vector3.forward)

        [Tooltip("Произвольная ось вращения: полная конструкция Vector3(x, y, z) — проекции оси, не угол")]
        public Vector3 arbitraryAxis = new Vector3(1f, 1f, 1f);

        public float arbitraryDegreesPerSecond = 80f; // град/с вокруг произвольной оси

        // переменная типа Quaternion для фиксации начального поворота (угол и ось поворота)
        private Quaternion startRotation;

        // переменная типа float для значения угла поворота
        private float angle;

        private void Start()
        {
            // фиксируем начальный поворот объекта через свойство transform.rotation
            startRotation = transform.rotation;
            angle = 0f;
        }

        private void Update()
        {
            if (mode == RotationMode.ArbitraryAxis)
            {
                // вращение вокруг произвольной оси в 3D-пространстве
                Vector3 axis = arbitraryAxis.sqrMagnitude > 0.0001f
                    ? arbitraryAxis.normalized
                    : Vector3.one.normalized;
                angle += arbitraryDegreesPerSecond * Time.deltaTime;
                transform.rotation = startRotation * Quaternion.AngleAxis(angle, axis);
                return;
            }

            // приращение угла поворота
            angle += degreesX * Time.deltaTime;
            float angleX = angle;
            float angleZ = angle * (degreesZ / Mathf.Max(degreesX, 0.0001f));

            // последовательные углы поворота вокруг обеих осей через ключевые вектора
            Quaternion rotationX = Quaternion.AngleAxis(angleX, Vector3.right);
            Quaternion rotationZ = Quaternion.AngleAxis(angleZ, Vector3.forward);

            // общий угол поворота объекта вокруг двух осей за каждый такт Update:
            // сначала поворот вокруг X, затем вокруг Z (вокруг мировых осей) —
            // порядок задан умножением кватернионов и не совпадает с эйлеровым
            // порядком компонент, поэтому при тех же скоростях вращение различается
            // с Rotation_Euler
            transform.rotation = startRotation * rotationZ * rotationX;
        }
    }
}
