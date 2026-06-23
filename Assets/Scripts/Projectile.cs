using UnityEngine;

[RequireComponent(typeof(PoolableObject))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private float _startingSpeed = 3;
    [SerializeField] private float _despawnTime = 5f;
    private PoolableObject _poolableObjectComponent;
    private float _actualSpeed;
    private float _repelSpeed;
    private float _timeAlive = 0f;
    private float _damage = 0;
    private bool _isRepelled = false;

    internal PoolableObject PoolableObjectComponent => _poolableObjectComponent;
    internal void SetDamage(float value) => _damage = value;

    private void OnValidate()
    {
        if (gameObject.layer != Layers.Projectile)
        {
            Debug.LogWarning(gameObject.name + " needs to be on Projectile layer");
        }
    }

    private void Awake()
    {
        _poolableObjectComponent = GetComponent<PoolableObject>();
    }

    private void OnEnable()
    {
        _timeAlive = 0f;
        _isRepelled = false;
        _actualSpeed = _startingSpeed;
        _repelSpeed = _startingSpeed * 1.5f;
    }

    private void Update()
    {
        CheckTimeAlive();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        transform.position += transform.forward * _actualSpeed * Time.deltaTime;
    }

    private void CheckTimeAlive()
    {
        _timeAlive += Time.deltaTime;
        if (_timeAlive > _despawnTime)
        {
            ReturnProjectileToPool();
        }
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (!_isRepelled && collider.CompareTag("Player"))
        {
            collider.gameObject.GetComponent<PlayerController>().TakeDamage(_damage);
            ReturnProjectileToPool();
        }
        else if (_isRepelled && collider.CompareTag("Enemy"))
        {
            collider.gameObject.GetComponent<EnemyHealth>().TakeDamage(_damage);
            ReturnProjectileToPool();
        }
    }

    private void ReturnProjectileToPool()
    {
        _poolableObjectComponent.ReturnToPool();
    }

    private Vector3 GetXandZPositionOnly(Vector3 positionVector)
    {
        return new Vector3(positionVector.x, transform.position.y, positionVector.z);
    }

    internal void Repel(Quaternion repellerRotation)
    {
        _isRepelled = true;
        _timeAlive = 0f;
        _actualSpeed = _repelSpeed;
        transform.rotation = repellerRotation;
    }

    internal void SetTarget(Vector3 targetPosition)
    {
        transform.LookAt(GetXandZPositionOnly(targetPosition));
    }
}
