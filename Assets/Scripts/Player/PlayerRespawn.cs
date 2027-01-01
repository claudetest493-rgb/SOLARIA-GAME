using UnityEngine;

namespace Solaria.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerRespawn : MonoBehaviour
    {
        [SerializeField] private float fallLimit = -8f;
        private const string CheckpointX = "solaria_checkpoint_x";
        private const string CheckpointY = "solaria_checkpoint_y";
        private const string CheckpointZ = "solaria_checkpoint_z";
        private Vector3 checkpoint;
        private CharacterController controller;
        private ThirdPersonController movement;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            movement = GetComponent<ThirdPersonController>();
            checkpoint = transform.position;
            if (PlayerPrefs.GetInt("solaria_checkpoint_saved", 0) == 1)
            {
                checkpoint = new Vector3(
                    PlayerPrefs.GetFloat(CheckpointX, checkpoint.x),
                    PlayerPrefs.GetFloat(CheckpointY, .05f),
                    PlayerPrefs.GetFloat(CheckpointZ, checkpoint.z));
            }
        }

        public void SetCheckpoint(Vector3 position)
        {
            checkpoint = position;
            PlayerPrefs.SetFloat(CheckpointX, checkpoint.x);
            PlayerPrefs.SetFloat(CheckpointY, checkpoint.y);
            PlayerPrefs.SetFloat(CheckpointZ, checkpoint.z);
            PlayerPrefs.SetInt("solaria_checkpoint_saved", 1);
            PlayerPrefs.Save();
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