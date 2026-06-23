using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolableEnemy : PoolableObject
{
    private EnemySpawner ownerSpawner;
    internal void SetOwnerSpawner(EnemySpawner spawner) => ownerSpawner = spawner;

    internal override void ReturnToPool()
    {
        ownerSpawner.OnEnemyKilled();
        base.ReturnToPool();
    }
}
