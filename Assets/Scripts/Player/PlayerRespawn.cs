using UnityEngine;

namespace Solaria.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerRespawn : MonoBehaviour
    {
        [SerializeField] private float fallLimit = -8f;
        private Vector3 checkpoint;
        private CharacterController controller;
        private ThirdPersonController movement;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            movement = GetComponent<ThirdPersonController>();
            checkpoint = transform.position;
        }

        public void SetCheckpoint(Vector3 position)
        {
            checkpoint = position;
        }

        private void LateUpdate()
        {
            if (transform.position.y >= fallLimit) return;
            controller.enabled = false;
            transform.position = checkpoint;
            controller.enabled = true;
            if (movement != null) movement.ResetAfterRespawn();
        }
    }
}