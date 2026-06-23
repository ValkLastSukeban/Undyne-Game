using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    private float movementForce = 10f;
    private float movementSpeed = 1f;
    private float maxMovementSpeed = 25f;
    private float rollForce = 10f;
    private Camera _mainCamera;
    private Rigidbody _Rigidbody;
    private Vector3 _movementVector = Vector3.zero;
    private float _actualVelocity;
    private Vector3 _playerPositionOnScreen;
    private Vector3 _clickPositionOnScreen;
    private bool _isDashing;
    internal float MovementSpeed => movementSpeed;

    private void Awake()
    {
        _mainCamera = Camera.main;
        _Rigidbody = GetComponent<Rigidbody>();
    }

    internal void Initialize(PlayerData playerValues)
    {
        movementForce = playerValues.MovementForce;
        movementSpeed = playerValues.MovementSpeed;
        maxMovementSpeed = playerValues.MaxMovementSpeed;
        rollForce = playerValues.RollForce;
    }

    internal void MovePlayer(Vector2 _inputVector)
    {
        _movementVector.x = _inputVector.x;
        _movementVector.z = _inputVector.y;
        _actualVelocity = _Rigidbody.velocity.magnitude;

        if (_actualVelocity < maxMovementSpeed)
        {
            _Rigidbody.AddForce(_movementVector * movementForce, ForceMode.Force);
        }
    }

    internal void ImpulseTowardsAttack(float _weaponMovementImpulse)
    {
        _Rigidbody.AddForce(transform.forward * _weaponMovementImpulse, ForceMode.Impulse);
    }

    internal void RotateTowardsMouse(Vector2 _mousePosition)
    {
        if (_mainCamera == null)
        {
            _mainCamera = Camera.main;
        }
        //Posição do player na tela
        _playerPositionOnScreen = _mainCamera.WorldToViewportPoint(transform.position);

        //Posição do mouse na tela
        _clickPositionOnScreen = _mainCamera.ScreenToViewportPoint(_mousePosition);

        // Angulo entre as duas posições
        float clickAngle = Mathf.Atan2(_clickPositionOnScreen.y - _playerPositionOnScreen.y, _clickPositionOnScreen.x - _playerPositionOnScreen.x) * Mathf.Rad2Deg - 90.0f;

        //É necessário antes negativar o angulo para inverter a rotação
        clickAngle = -clickAngle;
        transform.rotation = Quaternion.Euler(new Vector3(0f, clickAngle, 0f));
    }
    internal void RotateTowardsJoystick(Vector3 _attackInputAxis)
    {
        float attackDirection = Mathf.Atan2(_attackInputAxis.x, _attackInputAxis.y) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, attackDirection, 0);
    }

    internal void RotateTowardsMovement(Vector2 _movementAxis)
    {
        if (_movementAxis != Vector2.zero)
        {
            _movementAxis = Vector2.ClampMagnitude(_movementAxis, 1);
            float movementAngle = Mathf.Atan2(_movementAxis.x, _movementAxis.y) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(movementAngle * Vector3.up);
            //transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(movementAngle * Vector3.up), rotationSpeed * Time.fixedDeltaTime);
        }
    }

    internal void StartDash()
    {
        _isDashing = true;
        StartCoroutine(DashCouroutine());
    }

    internal void StopDash()
    {
        _isDashing = false;
    }

    private IEnumerator DashCouroutine()
    {
        _Rigidbody.velocity = Vector3.zero;
        while (_isDashing)
        {
            _Rigidbody.AddForce(transform.forward * rollForce, ForceMode.Force);
            yield return null;
        }
    }
}
