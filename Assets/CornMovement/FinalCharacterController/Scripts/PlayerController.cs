using System;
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
        public float gravity = 25f;
        public float jumpSpeed = 1.0f;

        [Header("Camera Setting")]
        public float lookSenseH = 0.1f;
        public float lookSenseV = 0.1f;
        public float lookLitmit = 89f;
        private PlayerLocalMovement _playerLocalMovement;
        private PlayerState _playerState;
        private Vector2 _cameraRotation = Vector2.zero;
        private Vector2 _playerTargetRotation = Vector2.zero;
        private float _verticalVelocity = 0f;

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
            HandleVerticalMovement();
            HandleLateralMovement();
        }
        private void UpdateMovementState()
        {
            bool isMovementInput = _playerLocalMovement.MovementInput != Vector2.zero;
            bool isMovingLaterally = IsMovingLaterally();
            bool isSprinting = _playerLocalMovement.SprintToggleOn && isMovingLaterally;
            bool isGrounded = IsGrounded();
            PlayerMovementState lateralState = isSprinting ? PlayerMovementState.Sprinting :
                                                isMovingLaterally || isMovementInput ? PlayerMovementState.Running : PlayerMovementState.Idling;
            _playerState.SetPlayerMovementState(lateralState);

            //control airborne state
            if (!isGrounded && _characterController.velocity.y >= 0)
            {
                _playerState.SetPlayerMovementState(PlayerMovementState.Jumping);
            }
            else if (!isGrounded && _characterController.velocity.y < 0)
            {
                _playerState.SetPlayerMovementState(PlayerMovementState.Falling);
            }
        }
        private void HandleVerticalMovement()
        {
            bool isGrounded = _playerState.IsGroundedState();
            if (isGrounded && _verticalVelocity < 0f)
                _verticalVelocity = 0f;
            _verticalVelocity -= gravity * Time.deltaTime;
            if (_playerLocalMovement.JumpPressed && isGrounded)
            {
                _verticalVelocity += Mathf.Sqrt(jumpSpeed * 3 * gravity);
            }
        }
        private void HandleLateralMovement()
        {
            // create quick references for current state
            bool isSprinting = _playerState.CurrentplayerMovementState == PlayerMovementState.Sprinting;
            bool isGrounded = _playerState.IsGroundedState();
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
            newVelocity.y += _verticalVelocity;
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
        private bool IsGrounded()
        {
            return _characterController.isGrounded;
        }
        #endregion
    }
}

