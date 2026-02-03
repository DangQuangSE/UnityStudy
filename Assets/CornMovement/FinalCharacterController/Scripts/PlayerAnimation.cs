using UnityEngine;

namespace CornMovement.FinalCharacterController
{
    public class PlayerAnimation : MonoBehaviour
    {
        [SerializeField] private Animator _animator;
        [SerializeField] private float locomotionBlendSpeed = 0.02f;
        private PlayerLocalMovement _playerLocalMovement;
        private PlayerState _playerState;
        private static int inputXHash = Animator.StringToHash("inputX");
        private static int inputYHash = Animator.StringToHash("inputY");
        private static int inputMagnitudeHash = Animator.StringToHash("inputMagnitude");
        private static int IsGroundedHash = Animator.StringToHash("isGrounded");
        private static int IsJumpingHash = Animator.StringToHash("isJumping");
        private static int IsFallingHash = Animator.StringToHash("isFalling");  
        private Vector3 _currentBlendInput = Vector3.zero;
        private void Awake()
        {
            _playerLocalMovement = GetComponent<PlayerLocalMovement>();
            _playerState = GetComponent<PlayerState>();
        }
        private void Update()
        {
            UpdateAnimationState();
        }
        private void UpdateAnimationState()
        {

            bool isSprinting = _playerState.CurrentplayerMovementState == PlayerMovementState.Sprinting;
            bool isIdling = _playerState.CurrentplayerMovementState == PlayerMovementState.Idling;  
            bool isRunning = _playerState.CurrentplayerMovementState == PlayerMovementState.Running;    
            bool isJumping = _playerState.CurrentplayerMovementState == PlayerMovementState.Jumping;    
            bool isFalling = _playerState.CurrentplayerMovementState == PlayerMovementState.Falling;
            bool isGrounded = _playerState.IsGroundedState();
          
            Vector2 inputTarget = isSprinting? _playerLocalMovement.MovementInput *1.5f : _playerLocalMovement.MovementInput;
            _currentBlendInput = Vector3.Lerp(_currentBlendInput, inputTarget, locomotionBlendSpeed * Time.deltaTime);
            _animator.SetBool(IsGroundedHash, isGrounded);
            _animator.SetBool(IsJumpingHash, isJumping);
            _animator.SetBool(IsFallingHash, isFalling);
            _animator.SetFloat(inputXHash, _currentBlendInput.x);
            _animator.SetFloat(inputYHash, _currentBlendInput.y);
            _animator.SetFloat(inputMagnitudeHash, _currentBlendInput.magnitude);
        }
    }
}
