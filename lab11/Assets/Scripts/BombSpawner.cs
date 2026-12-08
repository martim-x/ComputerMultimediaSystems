using UnityEngine;
namespace Lab11
{
    public class BombSpawner : MonoBehaviour
    {
        public GameObject prefab;
        public void Drop()
        {
            if (!prefab) return;
            Vector3 size=GetComponent<BoxCollider>().size;
            Vector3 center=transform.position+transform.forward*(size.z*2)+Vector3.up*12;
            for(int i=0;i<6;i++)
                Instantiate(prefab,center+transform.right*Random.Range(-size.x,size.x)+
                    transform.forward*Random.Range(-size.z,size.z),Quaternion.identity);
        }
    }
}