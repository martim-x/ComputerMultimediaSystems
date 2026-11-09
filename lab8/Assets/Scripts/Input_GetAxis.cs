using UnityEngine;

namespace Lab8
{
    /// <summary>
    /// labs/lab8.pdf, п. 10: перемещение и вращение куба через Input.GetAxis.
    /// Перемещение по горизонтали и вглубь — transform.Translate(x, 0, z),
    /// где x и z — две переменные типа float из Input.GetAxis("Horizontal")
    /// и Input.GetAxis("Vertical"). Вращение мышью — transform.Rotate(x, y, 0),
    /// где x и y из Input.GetAxis("Mouse Y") и Input.GetAxis("Mouse X").
    /// Вращение по вертикали ограничено 0..90 градусов через Mathf.Clamp.
    /// </summary>
    public class Input_GetAxis : MonoBehaviour
    {
        public float moveSpeed = 5f;    // скорость перемещения, м/с
        public float rotateSpeed = 100f; // скорость вращения мышью, град/с
        public float minVerticalAngle = 0f;  // нижний предел вращения по вертикали
        public float maxVerticalAngle = 90f; // верхний предел вращения по вертикали

        // созданные в классе переменные типа float: x и z — перемещение, x и y — вращение
        private float x;
        private float y;
        private float z;

        private void Update()
        {
            // перемещение по горизонтали и вглубь
            x = Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime;
            z = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;
            transform.Translate(x, 0f, z);

            // вращение мышью: x — вертикальная плоскость (Mouse Y), y — горизонтальная (Mouse X)
            x = Input.GetAxis("Mouse Y") * rotateSpeed * Time.deltaTime;
            y = Input.GetAxis("Mouse X") * rotateSpeed * Time.deltaTime;
            transform.Rotate(x, y, 0f);

            // ограничение вращения по вертикальной оси 0..90 градусов:
            // переопределяем угол для вращения по вертикали через Mathf.Clamp
            Vector3 euler = transform.eulerAngles;
            euler.x = Mathf.Clamp(euler.x, minVerticalAngle, maxVerticalAngle);
            transform.eulerAngles = euler;
        }
    }
}
