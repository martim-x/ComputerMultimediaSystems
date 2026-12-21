using UnityEngine;
namespace Lab11
{
    public class BombSpawner : MonoBehaviour
    {
        public GameObject prefab;
        public void Drop()
        {
            if (!prefab) return;
            Vector3 center = new Vector3(9, 12.45f, 11);
            for(int i=0;i<6;i++)
                Instantiate(prefab, center + new Vector3(2*(i%3-1), 0, 3*(i/3)-1.5f), Quaternion.identity);
        }
    }
}