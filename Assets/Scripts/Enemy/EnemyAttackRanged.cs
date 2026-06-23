using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ObjectPool))]
public class EnemyAttackRanged : EnemyAttack
{
    [Space]
    [SerializeField] private Transform _projectileSpawnPoint = null;
    private ObjectPool _objectPool = null;

    private void Awake()
    {
        _objectPool = GetComponent<ObjectPool>();
    }

    internal override void Attack(Vector3 targetPosition)
    {
        Projectile spawnedProjectile = _objectPool.GetPoolObject().GetComponent<Projectile>();
        spawnedProjectile.transform.position = _projectileSpawnPoint.position;
        spawnedProjectile.SetTarget(targetPosition);
        spawnedProjectile.SetDamage(base.Damage);
        spawnedProjectile.transform.gameObject.SetActive(true);
        base.Attack(targetPosition);
    }

}
