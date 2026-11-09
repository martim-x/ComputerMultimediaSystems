using UnityEngine;

namespace Lab9
{
    /// <summary>
    /// Скрипт плоскости (тема 9, labs/lab9.pdf): генерация объектов программным путём.
    /// Q — рождение куба над плоскостью в случайной точке в границах плоскости с Rigidbody (п. 3);
    /// Space — рождение сферы из префаба prefab1 методом Instantiate(prefab1, позиция, поворот) (п. 10);
    /// W — наклон плоскости вокруг оси Z, чтобы кубики сваливались (п. 5).
    /// </summary>
    public class SpawnCubes : MonoBehaviour
    {
        [Tooltip("Префаб сферы (public GameObject prefab1), рождаемый по Space")]
        public GameObject prefab1;

        [Tooltip("Материал рождаемых кубов (материалы лекции, п. 3 темы 9)")]
        public Material cubeMaterial;

        [Tooltip("Высота рождения объекта над плоскостью")]
        public float spawnHeight = 6f;

        [Tooltip("Угол наклона плоскости вокруг оси Z по клавише W")]
        public float tiltAngle = 40f;

        [Tooltip("Скорость наклона, градусов в секунду")]
        public float tiltSpeed = 90f;

        private float _tilt;
        private float _tiltTarget;

        /// <summary>Полуразмеры плоскости: примитив Plane занимает 10 × 10 единиц при scale = 1.</summary>
        public Vector2 HalfExtents => new Vector2(transform.localScale.x * 5f, transform.localScale.z * 5f);

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                SpawnCube();
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                SpawnFromPrefab();
            }

            if (Input.GetKeyDown(KeyCode.W))
            {
                _tiltTarget = tiltAngle; // запуск наклона вокруг оси Z
            }

            ApplyTilt();
        }

        private void ApplyTilt()
        {
            if (Mathf.Approximately(_tilt, _tiltTarget))
            {
                return;
            }

            _tilt = Mathf.MoveTowards(_tilt, _tiltTarget, tiltSpeed * Time.deltaTime);
            transform.localRotation = SpawnMath.TiltedRotation(_tilt);
        }

        /// <summary>
        /// Точка рождения объекта: случайная точка в границах плоскости, поднятая на spawnHeight
        /// над её поверхностью (локальная точка переводится в мировые координаты, поэтому
        /// после наклона объект рождается «над плоскостью» вдоль её нормали).
        /// </summary>
        public Vector3 NextSpawnPosition()
        {
            Vector2 halfExtents = HalfExtents;
            float localX = Random.Range(-halfExtents.x, halfExtents.x);
            float localZ = Random.Range(-halfExtents.y, halfExtents.y);
            return transform.TransformPoint(new Vector3(localX, spawnHeight, localZ));
        }

        /// <summary>Рождение куба над плоскостью с компонентой Rigidbody (п. 3 темы 9).</summary>
        public GameObject SpawnCube()
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "Cube";
            cube.transform.position = NextSpawnPosition();
            if (cubeMaterial != null)
            {
                cube.GetComponent<Renderer>().sharedMaterial = cubeMaterial;
            }

            cube.AddComponent<Rigidbody>();
            return cube;
        }

        /// <summary>Рождение сферы из префаба: Instantiate(prefab1, позиция, поворот) (п. 10 темы 9).</summary>
        public GameObject SpawnFromPrefab()
        {
            if (prefab1 == null)
            {
                return null;
            }

            return Instantiate(prefab1, NextSpawnPosition(), Quaternion.identity);
        }
    }
}
