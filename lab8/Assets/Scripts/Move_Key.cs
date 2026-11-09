using UnityEngine;

namespace Lab8
{
    /// <summary>
    /// labs/lab8.pdf, п. 9: перемещение Capsule по всем осям при нажатии клавиш
    /// через Input.GetKey(KeyCode.Q). W/S — вверх/вниз (ось Y), A/D — влево/вправо
    /// (ось X), Q/E — приближение/отдаление (ось Z).
    /// </summary>
    public class Move_Key : MonoBehaviour
    {
        public float speedX = 3f; // влево/вправо: A и D
        public float speedY = 2f; // вверх/вниз: W и S
        public float speedZ = 3f; // приближение/отдаление: Q и E

        private void Update()
        {
            Vector3 position = transform.position;

            if (Input.GetKey(KeyCode.W))
            {
                position.y += speedY * Time.deltaTime; // вверх
            }

            if (Input.GetKey(KeyCode.S))
            {
                position.y -= speedY * Time.deltaTime; // вниз
            }

            if (Input.GetKey(KeyCode.A))
            {
                position.x -= speedX * Time.deltaTime; // влево
            }

            if (Input.GetKey(KeyCode.D))
            {
                position.x += speedX * Time.deltaTime; // вправо
            }

            if (Input.GetKey(KeyCode.Q))
            {
                position.z += speedZ * Time.deltaTime; // приближение
            }

            if (Input.GetKey(KeyCode.E))
            {
                position.z -= speedZ * Time.deltaTime; // отдаление
            }

            transform.position = position;
        }
    }
}
