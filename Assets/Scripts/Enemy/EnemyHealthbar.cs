using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthbar : HealthBar
{
    [SerializeField] private Vector3 _center = Vector3.zero;
    [SerializeField] private Transform _owner;
    private Camera _mainCamera;

    internal void Initialize(Transform owner, Transform healthBarHolder)
    {
        _mainCamera = Camera.main;
        _owner = owner;
        transform.SetParent(healthBarHolder.transform);
        RotateTowardsCamera();
    }

    private void RotateTowardsCamera()
    {
        transform.rotation = _mainCamera.transform.rotation;
    }

    private void Update()
    {
        FollowOwner();
    }

    private void FollowOwner()
    {
        transform.position = _owner.position + _center;
    }
}
