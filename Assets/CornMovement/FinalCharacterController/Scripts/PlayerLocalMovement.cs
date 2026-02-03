using UnityEngine;
using UnityEngine.InputSystem;

namespace CornMovement.FinalCharacterController
{
    [DefaultExecutionOrder(-2)]
    public class PlayerLocalMovement : MonoBehaviour, PlayerControls.IPlayerMovementActions

    {
        [SerializeField] private bool holdToSprint = true;
        public bool SprintToggleOn { get; private set; }
        public PlayerControls PlayerControls { get; private set; }
        public Vector2 MovementInput { get; private set; }
        public Vector2 LookInput { get; private set; }
        public bool JumpPressed { get; private set; }
        private void OnEnable()
        {
            PlayerControls = new PlayerControls();
            PlayerControls.Enable();
            PlayerControls.PlayerMovement.Enable();
            PlayerControls.PlayerMovement.SetCallbacks(this);
        }
        private void OnDisable()
        {
            PlayerControls.PlayerMovement.Disable();
            PlayerControls.PlayerMovement.RemoveCallbacks(this);
        }
        private void LateUpdate()
        {
            JumpPressed = false;
        }
        public void OnMovement(InputAction.CallbackContext context)
        {
            MovementInput = context.ReadValue<Vector2>();
            print(MovementInput);
        }

        public void OnLook(InputAction.CallbackContext context)
        {
            LookInput = context.ReadValue<Vector2>();
        }

        public void OnToggleSprint(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                SprintToggleOn = holdToSprint || !SprintToggleOn;
            }
            else if (context.canceled)
            {
                SprintToggleOn = !holdToSprint && SprintToggleOn;
            }
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (!context.performed) return;
            JumpPressed = true;
        }
    }
}