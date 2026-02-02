using UnityEngine;

namespace CornMovement.FinalCharacterController
{
    [DefaultExecutionOrder(-1)]
    public class PlayerController : MonoBehaviour
    {
        #region Class Variables
        [Header("Component")]
        [SerializeField] private CharacterController _characterController;
        [SerializeField] private Camera _camera;

        [Header("Base Movement")]
        public float runAcceleration = 0.25f;
        public float runSpeed = 4f;
        public float sprintAcceleration = 0.5f;
        public float sprintSpeed = 7f;
        public float drag = 0.1f;
        public float movingThreshold = 0.01f;

        [Header("Camera Setting")]
        public float lookSenseH = 0.1f;
        public float lookSenseV = 0.1f;
        public float lookLitmit = 89f;
        private PlayerLocalMovement _playerLocalMovement;
        private PlayerState _playerState;
        private Vector2 _cameraRotation = Vector2.zero;
        private Vector2 _playerTargetRotation = Vector2.zero;

        #endregion
        #region Startup

        private void Awake()
        {
            _playerLocalMovement = GetComponent<PlayerLocalMovement>();
            _playerState = GetComponent<PlayerState>();
        }
        #endregion
        #region Update Logic
        private void Update()
        {
            UpdateMovementState();
            HandleLateralMovement();
        }
        private void UpdateMovementState()
        {
            bool isMovementInput = _playerLocalMovement.MovementInput != Vector2.zero;
            bool isMovingLaterally = IsMovingLaterally();
            bool isSprinting = _playerLocalMovement.SprintToggleOn && isMovingLaterally;
            PlayerMovementState lateralState = isSprinting ? PlayerMovementState.Sprinting :
                                                isMovingLaterally || isMovementInput ? PlayerMovementState.Running : PlayerMovementState.Idling;
            _playerState.SetPlayerMovementState(lateralState);
        }
        private void HandleLateralMovement()
        {
            // create quick references for current state
            bool isSprinting = _playerState.CurrentplayerMovementState == PlayerMovementState.Sprinting;
            //state dependent acceleration and speed
            float lateralAcceleration = isSprinting ? sprintAcceleration : runAcceleration; 
            float clampLaterMagnitude = isSprinting ? sprintSpeed : runSpeed;
            Vector3 cameraForwardXZ = new Vector3(_camera.transform.forward.x, 0f, _camera.transform.forward.z).normalized;
            Vector3 camereRightXZ = new Vector3(_camera.transform.right.x, 0f, _camera.transform.right.z).normalized;
            Vector3 movementDirection = cameraForwardXZ * _playerLocalMovement.MovementInput.y + camereRightXZ * _playerLocalMovement.MovementInput.x;
          
            Vector3 movementDelta = movementDirection * lateralAcceleration;
            Vector3 newVelocity = _characterController.velocity + movementDelta;
            //add drag to player
            Vector3 currentDrag = newVelocity * drag * Time.deltaTime;
            newVelocity = (newVelocity.magnitude > drag * Time.deltaTime) ? newVelocity - currentDrag : Vector3.zero;
            newVelocity = Vector3.ClampMagnitude(newVelocity, clampLaterMagnitude);
            _characterController.Move(newVelocity * Time.deltaTime);
        }
        #endregion
        #region LateUpdate Logic
        private void LateUpdate()
        {
            _cameraRotation.x += _playerLocalMovement.LookInput.x * lookSenseH;
            _cameraRotation.y = Mathf.Clamp(_cameraRotation.y - _playerLocalMovement.LookInput.y * lookSenseV, -lookLitmit, lookLitmit);
            _playerTargetRotation.x += transform.eulerAngles.x + lookSenseH * _playerLocalMovement.LookInput.x;
            transform.rotation = Quaternion.Euler(0f, _playerTargetRotation.x, 0f);
            _camera.transform.rotation = Quaternion.Euler(_cameraRotation.y, _cameraRotation.x, 0f);
        }
        #endregion
        #region State Check
        private bool IsMovingLaterally()
        {
            Vector3 laterallyVelocity = new Vector3(_characterController.velocity.x, 0f, _characterController.velocity.z);
            return laterallyVelocity.magnitude > movingThreshold;
        }
        #endregion
    }
}

