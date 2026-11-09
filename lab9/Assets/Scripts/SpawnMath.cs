using UnityEngine;

namespace Lab9
{
    /// <summary>
    /// Чистая математика генерации объектов и удара щелчком — без устройств ввода и физики.
    /// Используется скриптами и численно проверяется в редакторе (Lab9Validation).
    /// </summary>
    public static class SpawnMath
    {
        /// <summary>
        /// Случайная локальная точка над плоскостью в её границах. Детерминированный источник
        /// случайности (System.Random с сидом) — для воспроизводимых численных проверок.
        /// </summary>
        public static Vector3 RandomLocalPoint(Vector2 halfExtents, float height, System.Random random)
        {
            float x = (float)(random.NextDouble() * 2.0 - 1.0) * halfExtents.x;
            float z = (float)(random.NextDouble() * 2.0 - 1.0) * halfExtents.y;
            return new Vector3(x, height, z);
        }

        /// <summary>Лежит ли локальная точка в границах плоскости (с допуском tolerance).</summary>
        public static bool IsInsidePlane(Vector3 localPoint, Vector2 halfExtents, float tolerance = 0.001f)
        {
            return localPoint.x >= -halfExtents.x - tolerance && localPoint.x <= halfExtents.x + tolerance
                && localPoint.z >= -halfExtents.y - tolerance && localPoint.z <= halfExtents.y + tolerance;
        }

        /// <summary>
        /// Вектор силы удара (п. 12–13 темы 9а): distance = (target - collid).normalized,
        /// затем collid = distance * force. Удар направлен от камеры в точку щелчка.
        /// </summary>
        public static Vector3 HitForce(Vector3 targetPoint, Vector3 cameraPosition, float force)
        {
            Vector3 distance = (targetPoint - cameraPosition).normalized;
            return distance * force;
        }

        /// <summary>Поворот наклона плоскости вокруг оси Z на заданный угол.</summary>
        public static Quaternion TiltedRotation(float angleZ)
        {
            return Quaternion.Euler(0f, 0f, angleZ);
        }
    }
}
