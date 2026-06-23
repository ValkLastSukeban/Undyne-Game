using System;
using UnityEngine;

public class OnScreenJoystick : MonoBehaviour
{
    [SerializeField] private PlayerControllerChannelSO _playerControllerChannel;
    [SerializeField] private Transform _joystickBackground = null;
    [SerializeField] private Transform _joystickKnob = null;
    [SerializeField] private float _knobMaximumOffset = 150f;
    private InputActions _inputActions;
    private Camera _mainCamera;
    private float _screenWidth;
    private float _screenHeight;
    private Vector2 _joystickArea;
    private Vector3 _joystickDefaultPosition;
    private Vector2 _backgroundViewportPosition;
    private Vector2 _touchDistanceFromBackground;
    private bool _isTouchingJoystickArea = false;
    private bool _isInputStarted = false;

    private void OnEnable()
    {
        _inputActions.Enable();
    }

    private void OnDisable()
    {
        _inputActions.Disable();
    }

    private void Awake()
    {
        if(_inputActions == null)
        {
            _inputActions = new InputActions();
        }
        if(_mainCamera == null)
        {
            
        }
    }

    private void Start()
    {
        SubscribeInput();
        SetJoystickDefaultScreenPosition();
        GetScreenSize();
        SetTouchableArea();
    }

    private void SubscribeInput()
    {
        _inputActions.Player.Touch.started += ctx => OnTouchStarted();
        _inputActions.Player.TouchPosition.performed += ctx => OnTouchDragPerformed();
        _inputActions.Player.Touch.canceled += ctx => OnTouchCanceled();
    }


    private void SetJoystickDefaultScreenPosition()
    {
        _joystickDefaultPosition = _joystickBackground.position;
    }

    private void GetScreenSize()
    {
        _screenHeight = Screen.height;
        _screenWidth = Screen.width;
    }

    private void SetTouchableArea()
    {
        _joystickArea.x = _screenWidth / 4;
        _joystickArea.y = _screenHeight;
    }
    
    private void OnTouchStarted()
    {
        MoveJoystick(_inputActions.Player.TouchPosition.ReadValue<Vector2>()); 
    }

    private void OnTouchDragPerformed()
    {
        MoveKnob(_inputActions.Player.TouchPosition.ReadValue<Vector2>());
        SendMovementInput(Vector2.ClampMagnitude(_touchDistanceFromBackground, 1));
    }

    private void OnTouchCanceled()
    {
        ResetJoystickPosition();
        SendMovementInput(Vector2.zero);
    }
    private void MoveJoystick(Vector2 touchPosition)
    {
        if (_mainCamera == null)
        {
            FindCamera();
        }

        _backgroundViewportPosition = _mainCamera.ScreenToViewportPoint(touchPosition);
        _backgroundViewportPosition.x *= _screenWidth;
        _backgroundViewportPosition.y *= _screenHeight;

        if (!TouchIsOnTouchableArea())
        {
            return;
        }
        _isInputStarted = true;

        _joystickBackground.position = _backgroundViewportPosition;
        _joystickKnob.position = _backgroundViewportPosition;
    }

    private void MoveKnob(Vector2 touchPosition)
    {
        if (!_isTouchingJoystickArea || !_isInputStarted)
        {
            return;
        }
        _touchDistanceFromBackground = touchPosition - new Vector2(_joystickBackground.position.x, _joystickBackground.position.y);
        _joystickKnob.position = _joystickBackground.position + Vector3.ClampMagnitude(_touchDistanceFromBackground, _knobMaximumOffset);
    }
    private void SendMovementInput(Vector2 input)
    {
        _playerControllerChannel.SendMovementInput(input);
    }
    private void ResetJoystickPosition()
    {
        if (!_isTouchingJoystickArea)
        {
            return;
        }
        _joystickBackground.position = _joystickDefaultPosition;
        _joystickKnob.position = _joystickDefaultPosition;
        _isInputStarted = false;
    }

    private void FindCamera()
    {
        if (Camera.main != null)
        {
            _mainCamera = Camera.main;
        }
        else
        {
            Debug.LogWarning("No main camera found, creating one");
            _mainCamera = Instantiate(new Camera());
        }
    }

    private bool TouchIsOnTouchableArea()
    {
        if(_backgroundViewportPosition.x > _joystickArea.x)
        {
            _isTouchingJoystickArea = false;
        }
        else
        {
            _isTouchingJoystickArea = true;
        }
        return _isTouchingJoystickArea;
    }
    
}
