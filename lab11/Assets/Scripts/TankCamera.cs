using UnityEngine;
namespace Lab11
{
    public sealed class TankCamera : MonoBehaviour
    {
        public Transform target;
        void LateUpdate()
        {
            if (!target) return;
            var position=target.position+Vector3.up*6.5f-target.forward*10f+target.right*3f;
            transform.position=Vector3.Lerp(transform.position,position,1-Mathf.Exp(-8f*Time.deltaTime));
            transform.LookAt(target.position+target.forward*6f+Vector3.up*1.1f);
        }
    }
}
