using UnityEngine;

namespace Lab8
{
    /// <summary>
    /// labs/lab8.pdf, п. 5: вращение куба вокруг вертикальной оси Y
    /// методом Rotate() в Update().
    /// </summary>
    public class Rotation_Rotate : MonoBehaviour
    {
        public float degreesPerSecond = 90f; // скорость вращения вокруг Y, град/с

        private void Update()
        {
            // вращение вокруг вертикальной оси Y методом Rotate()
            transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f);
        }
    }
}
