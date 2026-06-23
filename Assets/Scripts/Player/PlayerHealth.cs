public class PlayerHealth : Health
{
    private PlayerController _playerController = null;
    internal void SetHealthbar(HealthBar healthBar) => base._healthBar = healthBar;

    internal override void OnValidate()
    {
        
    }
    internal void Initialize(float maxHealth, PlayerController playerController)
    {
        base.Initialize(maxHealth);
        _playerController = playerController;
    }

    internal override void Die()
    {
        base.Die();
        _playerController.OnDie();
    }
}
