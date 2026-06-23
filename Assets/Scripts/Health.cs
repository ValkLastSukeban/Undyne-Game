using UnityEngine;

public abstract class Health : MonoBehaviour
{
    [SerializeField] protected private HealthBar _healthBar;
    private float _maxHealth = 100f;
    private bool isAlive;

    internal bool IsAlive => isAlive;

    private float _actualHealth;

    internal virtual void OnValidate()
    {
        if (_healthBar == null)
        {
            Debug.Log(gameObject.name + " has no health bar asigned");
        }
    }

    internal virtual void Initialize(float maxHealth)
    {
        isAlive = true;
        _maxHealth = maxHealth;
        _actualHealth = maxHealth;
        _healthBar.UpdateHealthBarFilling(_actualHealth, maxHealth);
        _healthBar.Show();
    }

    internal void HealLife(float healAmount)
    {
        if (!isAlive)
        {
            return;
        }
        else
        {
            if (_actualHealth + healAmount > _maxHealth)
            {
                _actualHealth = _maxHealth;
            }
            else
            {
                _actualHealth += healAmount;
            }
        }
        OnHealthValuesChange();
    }

    internal virtual void TakeDamage(float damageAmount)
    {
        _actualHealth -= damageAmount;
        
        OnHealthValuesChange();
    }

    private void CheckIfIsAlive()
    {
        if (_actualHealth <= 0 && isAlive)
        {
            Die();
        }
    }

    internal virtual void Die()
    {
        _healthBar.Hide();
        isAlive = false;
    }

    private void OnHealthValuesChange()
    {
        _healthBar.UpdateHealthBarFilling(_actualHealth, _maxHealth);
        CheckIfIsAlive();
    }
}
