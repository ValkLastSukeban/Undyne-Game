using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectHealthbar : HealthBar
{
    [SerializeField] private Vector3 _offSet = Vector3.zero;
    private Camera _mainCamera;

    internal void Initialize(Transform healthBarHolder)
    {
        _mainCamera = Camera.main;
        transform.SetParent(healthBarHolder);
        SetInitialPosition(_offSet);
        RotateTowardsCamera();
    }
    private void SetInitialPosition(Vector3 offSet)
    {
        transform.position += offSet;
    }
    private void RotateTowardsCamera()
    {
        transform.rotation = _mainCamera.transform.rotation;
    }
}
