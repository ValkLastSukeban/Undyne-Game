using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupAttackSpeed : Pickupabble
{
    [SerializeField] private float attackSpeedBonus = 0.2f;
    [SerializeField] private float time = 10f;
    public override void OnPickupAction(PlayerController _picker)
    {
    
        _picker.IncreaseAttackSpeed(attackSpeedBonus, time);
        Destroy(gameObject);
        
    }
}
