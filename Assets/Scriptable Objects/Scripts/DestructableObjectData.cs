using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Destructable Object Data", menuName = "Scriptable Objects/Destructable Object")]
public class DestructableObjectData : ScriptableObject
{
    [SerializeField] private float _maxHealth = 5.0f;

    internal float MaxHealth => _maxHealth;
}
