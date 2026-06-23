using UnityEngine;

public class EnemyHealth : Health
{
    private EnemyController _enemyController;
    internal void Initialize(float maxHealth,Transform healthBarHolder, EnemyController enemyController)
    {
        base.Initialize(maxHealth);
        (base._healthBar as EnemyHealthbar).Initialize(transform, healthBarHolder);
        _enemyController = enemyController;
    }

    internal override void TakeDamage(float damageAmount)
    {
        base.TakeDamage(damageAmount);
        _enemyController.TookDamage();
    }

}
