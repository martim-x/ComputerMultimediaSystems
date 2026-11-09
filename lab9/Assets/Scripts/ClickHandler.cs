using UnityEngine;
using UnityEngine.EventSystems;

namespace Lab9
{
    /// <summary>
    /// Обработка щелчков мышью по объекту (тема 9а, labs/lab9a.pdf).
    /// Скрипт реализует IPointerClickHandler; при каждом щелчке меняет цвет объекта
    /// на случайный RGB, затем (факультативная часть, п. 10–14) бьёт Rigidbody
    /// в точке щелчка методом AddForceAtPosition.
    /// </summary>
    public class ClickHandler : MonoBehaviour, IPointerClickHandler
    {
        [Tooltip("Сила удара (переменная целого типа, п. 11)")]
        public int force = 100;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData == null)
            {
                return;
            }

            // П. 6: цвет по схеме RGB случайным образом.
            float red = Random.Range(0f, 1f);
            float green = Random.Range(0f, 1f);
            float blue = Random.Range(0f, 1f);
            Color col1 = new Color(red, green, blue);
            gameObject.GetComponent<Renderer>().material.color = col1;

            // Факультативная часть (п. 10–14): удар в точке щелчка.
            Vector3 target = eventData.pointerPressRaycast.worldPosition;
            Vector3 collid = Camera.main.transform.position;
            Vector3 distance = (target - collid).normalized;
            collid = distance * force;
            gameObject.GetComponent<Rigidbody>().AddForceAtPosition(collid, target);
        }
    }
}
