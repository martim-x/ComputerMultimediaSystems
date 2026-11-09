using UnityEngine;

namespace Lab7
{
    /// <summary>
    /// Чистая (не зависящая от устройств ввода и времени) математика FPS-контроллера.
    /// Используется и в рантайме, и в редакторной проверке Lab7/Проверить проект.
    /// </summary>
    public static class FirstPersonMotion
    {
        /// <summary>Переводит WASD-вектор (x = A/D, y = W/S) в горизонтальное направление мира по углу yaw.</summary>
        public static Vector3 PlanarDirection(float yawDegrees, Vector2 input)
        {
            Quaternion yaw = Quaternion.Euler(0f, yawDegrees, 0f);
            Vector3 forward = yaw * Vector3.forward;
            Vector3 right = yaw * Vector3.right;
            Vector3 direction = forward * input.y + right * input.x;
            // Диагональ не должна быть быстрее прямого хода.
            return direction.sqrMagnitude > 1f ? direction.normalized : direction;
        }

        /// <summary>Ограничивает наклон камеры, сохраняя накопленный угол в диапазоне [-maxPitch, maxPitch].</summary>
        public static float ClampPitch(float pitchDegrees, float maxPitchDegrees)
        {
            float limit = Mathf.Abs(maxPitchDegrees);
            return Mathf.Clamp(pitchDegrees, -limit, limit);
        }

        /// <summary>Вертикальная скорость прыжка, дающая заданную высоту при заданной гравитации.</summary>
        public static float JumpVelocity(float jumpHeight, float gravity)
        {
            return Mathf.Sqrt(Mathf.Max(0f, jumpHeight) * -2f * Mathf.Min(gravity, -0.01f));
        }
    }
}
