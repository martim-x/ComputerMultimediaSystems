using UnityEngine;

namespace Lab10
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class GateZone : MonoBehaviour
    {
        public Transform LeftLeaf;
        public Transform RightLeaf;
        public Transform Rotor;
        [SerializeField] private float leafDistance = 1.65f;
        [SerializeField] private float gateSpeed = 3.4f;
        [SerializeField] private float flightLength = 10f;
        [SerializeField] private float flightSpeed = 1.8f;
        [SerializeField] private float rotorDegreesPerSecond = 145f;

        private Vector3 leftClosed;
        private Vector3 rightClosed;
        private Vector3 rotorOrigin;
        private float gateOffset;
        private float flightDistance;
        private bool playerInside;

        private void Awake()
        {
            leftClosed = LeftLeaf.position;
            rightClosed = RightLeaf.position;
            rotorOrigin = Rotor.position;
        }

        private void OnTriggerEnter(Collider col)
        {
            if (col.name == "player") playerInside = true;
        }

        private void OnTriggerExit(Collider col)
        {
            if (col.name == "player") playerInside = false;
        }

        private void FixedUpdate()
        {
            float target = playerInside ? leafDistance : 0f;
            if (Mathf.Approximately(gateOffset, target)) return;
            gateOffset = Mathf.MoveTowards(gateOffset, target, gateSpeed * Time.fixedDeltaTime);
            LeftLeaf.position = leftClosed + Vector3.left * gateOffset;
            RightLeaf.position = rightClosed + Vector3.right * gateOffset;
        }

        private void OnTriggerStay(Collider col)
        {
            if (col.name != "robot") return;
            float dt = Time.fixedDeltaTime;
            flightDistance = Mathf.Repeat(flightDistance + flightSpeed * dt, flightLength * 2f);
            Rotor.position = rotorOrigin + Vector3.back * Mathf.PingPong(flightDistance, flightLength);
            Rotor.Rotate(Vector3.up, rotorDegreesPerSecond * dt, Space.World);
        }
    }
}
