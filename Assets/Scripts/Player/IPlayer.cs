internal interface IPlayer
{
    void IncreaseAttackSpeed(float _attackSpeedIncrease, float _time);
    void DecreaseAttackSpeed(float _attackSpeedReduction, float _time);
    void IncreaseMoveSpeed(float _moveSpeedIncrease, float _time);
    void DecreaseMoveSpeed(float _moveSpeedReduction, float _time);
    void HealLife(float _amountHealed);
    void TakeDamage(float _amountDamaged);
}
