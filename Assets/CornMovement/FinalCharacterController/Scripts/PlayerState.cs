using UnityEngine;

namespace CornMovement.FinalCharacterController
{
    public class PlayerState : MonoBehaviour
    {
        [field: SerializeField] public PlayerMovementState CurrentplayerMovementState { get; private set; } = PlayerMovementState.Idling;
        public void SetPlayerMovementState(PlayerMovementState newState)
        {
            CurrentplayerMovementState = newState;
        }
    }
    public enum PlayerMovementState
    {
        Idling = 0,
        Walking = 1,
        Running = 2,
        Sprinting = 3,
        Jumping = 4,
        Falling = 5,
        Strafing = 6
    }
}



