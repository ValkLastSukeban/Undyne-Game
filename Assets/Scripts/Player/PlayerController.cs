using System;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

public class PlayerController : MonoBehaviour, IPlayer
{
    public void IncreaseAttackSpeed(float _attackSpeedIncrease, float _time)
    {
        StartCoroutine(_attackComponent.EquippedWeapon.IncreaseAttackSpeed(_attackSpeedIncrease, _time));
        _animationComponent.SetAttackSpeed(_attackComponent.EquippedWeapon.AttackSpeed);
    }

    public void DecreaseAttackSpeed(float _attackSpeedReduction, float _time)
    {
        StartCoroutine(_attackComponent.EquippedWeapon.DecreaseAttackSpeed(_attackSpeedReduction, _time));
        _animationComponent.SetAttackSpeed(_attackComponent.EquippedWeapon.AttackSpeed);
    }

    public void IncreaseMoveSpeed(float _moveSpeedIncrease, float _time)
    {
        _animationComponent.SetMovementSpeed(_movementComponent.MovementSpeed);
    }

    public void DecreaseMoveSpeed(float _moveSpeedReduction, float _time)
    {
        _animationComponent.SetMovementSpeed(_movementComponent.MovementSpeed);
    }

    public void HealLife(float _amountHealed)
    {
        _healthComponent.HealLife(_amountHealed);
    }

    public void TakeDamage(float _amountDamaged)
    {
        _healthComponent.TakeDamage(_amountDamaged);
    }

    [SerializeField] private PlayerControllerChannelSO _playerControllerChannel = null;
    [SerializeField] private PlayerData _playerData = null;
    [SerializeField] private Vector3 _targetPosition = Vector3.zero;
    
    private GameManager _gameManager;
    private InputActions _inputActionsMap;
    private PlayerAnimationManager _animationComponent;
    private PlayerMovement _movementComponent;
    private PlayerAttackManager _attackComponent;
    private PlayerHealth _healthComponent;
    private Vector2 _movementInputAxis = Vector2.zero;
    private Vector2 _attackInputAxis = Vector2.zero;
    private Mouse _connectedMouse;
    private bool _attackInput;

    internal PlayerData PlayerData => _playerData;
    internal Vector3 TargetPosition => (transform.position + _targetPosition);

    internal void Initialize(GameManager gameManager)
    {
        _gameManager = gameManager;
    }

    private void Awake()
    {
        _inputActionsMap = new InputActions();
        _animationComponent = GetComponent<PlayerAnimationManager>();
        _movementComponent = GetComponent<PlayerMovement>();
        _attackComponent = GetComponent<PlayerAttackManager>();
        _healthComponent = GetComponent<PlayerHealth>();
    }

    private void OnEnable()
    {
        _inputActionsMap.Enable();
    }

    private void OnDisable()
    {
        _inputActionsMap.Disable();
    }

    private void Start()
    {
        SubscribeChannel();
        SubscribeInputs();
        _movementComponent.Initialize(_playerData);
        _attackComponent.Initialize();
        _healthComponent.Initialize(_playerData.MaxHealth,this);
        _animationComponent.Initialize(_attackComponent.EquippedWeapon.AttackSpeed, _movementComponent.MovementSpeed);
    }
    private void SubscribeChannel()
    {
        _playerControllerChannel.OnSendMovementInput += SetMovementInput;
    }

    private void SubscribeInputs()
    {
        _inputActionsMap.Player.Dash.performed += ctx => OnDashPerformed();

        _inputActionsMap.Player.AttackButton.performed += ctx => OnAttackPerformed();
        _inputActionsMap.Player.AttackButton.canceled += ctx => OnAttackCanceled();

        _inputActionsMap.Player.Move.performed += OnMovePerformed;
        _inputActionsMap.Player.Move.canceled += ctx => OnMoveCanceled();
    }

    private void SetMovementInput(Vector2 input)
    {
        _movementInputAxis = input;
    }

    private void FixedUpdate()
    {
        Move();
        Attack();
    }

    public void Move()
    {
        if (IsReadyToAct() && _movementInputAxis != Vector2.zero)
        {
            _movementComponent.MovePlayer(_movementInputAxis);
            _movementComponent.RotateTowardsMovement(_movementInputAxis);
            _animationComponent.SetIsMoving(true);
        }
        if (!IsReadyToAct() || _movementInputAxis == Vector2.zero)
        { 
            _animationComponent.SetIsMoving(false);
        }
    }

    private void Attack()
    {
        if (_attackInput && IsReadyToAct())
        {
            _animationComponent.SetIsMoving(false);
            #if UNITY_STANDALONE
            if (_connectedMouse != null)
            {
                _movementComponent.RotateTowardsMouse(_inputActionsMap.Player.MousePosition.ReadValue<Vector2>());
            }
            #endif
            _animationComponent.StartAttacking(_attackComponent.EquippedWeapon.AttackNumber);
            _movementComponent.ImpulseTowardsAttack(_attackComponent.EquippedWeapon.MovementImpulse);
            _attackComponent.Attack();
        }
    }

    internal void OnDie()
    {
        _animationComponent.SetIsAlive(false);
        _gameManager.GameOver();
    }

    private bool IsReadyToAct()
    {
        if (_healthComponent.IsAlive)
        {
            if (_animationComponent.GetIsAttacking() == false && _animationComponent.GetIsDashing() == false)
            {
                return true;
            }
        }
        return false;
    }

    private void OnMovePerformed(CallbackContext ctx)
    {
        SetMovementInput(ctx.ReadValue<Vector2>());
    }

    private void OnMoveCanceled()
    {
        SetMovementInput(Vector2.zero);
    }

    public void OnDashPerformed()
    {
        if (IsReadyToAct())
        {
            _animationComponent.SetIsMoving(false);
            _animationComponent.SetIsDashing(true);
            _movementComponent.RotateTowardsMovement(_movementInputAxis);
            _movementComponent.StartDash();
        }
    }

    private void OnAttackPerformed()
    {
        _attackInput = true;
    }

    private void OnAttackCanceled()
    {
        _attackInput = false;
    }

    public void OnAttackAnimationFinished()
    {
        _animationComponent.FinishAttacking();
        _attackComponent.OnFinishedAttacking();
    }

    public void OnFinishedDashing()
    {
        _animationComponent.SetIsDashing(false);
        _movementComponent.StopDash();
    }
}
