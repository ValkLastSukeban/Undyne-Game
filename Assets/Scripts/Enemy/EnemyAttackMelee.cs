using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class EnemyAttackMelee : EnemyAttack
{
    private void OnValidate(){
        if(gameObject.layer != Layers.Enemy){
            Debug.LogWarning(gameObject + " needs to be on " + Layers.Enemy + " layer");
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.transform.GetComponent<PlayerController>().TakeDamage(base.Damage);
        }
    }
}
