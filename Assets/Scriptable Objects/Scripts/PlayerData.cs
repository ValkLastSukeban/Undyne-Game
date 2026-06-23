using UnityEngine;

[CreateAssetMenu(fileName = "Player Data", menuName = "Scriptable Objects/Player Data")]
public class PlayerData : ScriptableObject
{
    [SerializeField] private float maxHealth = 100;
    [SerializeField] private float movementForce = 10f;
    [SerializeField] private float movementSpeed = 1f;
    [SerializeField] private float maxMovementSpeed = 25f;
    [SerializeField] private float rollForce = 10f;

    internal float MaxHealth => maxHealth;
    internal float MovementForce => movementForce;
    internal float MovementSpeed => movementSpeed;
    internal float MaxMovementSpeed => maxMovementSpeed;
    internal float RollForce => rollForce;
}
