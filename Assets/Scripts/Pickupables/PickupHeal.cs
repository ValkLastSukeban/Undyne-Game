using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupHeal : Pickupabble
{
    public override void OnPickupAction(PlayerController _picker)
    {
        _picker.HealLife(25);
        Destroy(gameObject);
    }
}
