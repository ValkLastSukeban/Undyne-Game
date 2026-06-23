using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class EnemyAttackElite : EnemyAttack
{
    [Space]
    [SerializeField] private BoxCollider warningBoxCollider = null;
    [SerializeField] private BoxCollider damagingBoxCollider = null;
    [SerializeField] private float preparingTime = 1f;
    [SerializeField] private float damagingTime = 0.1f;
    private bool isPreparingAttack = false;
    internal bool IsPreparingAttack => isPreparingAttack;
    [SerializeField] private MeshRenderer meshRenderer = null;

    internal override void Attack(Vector3 targetPosition)
    {
        base.Attack(targetPosition);

        //Ativar o collider do ataque em questão para checar colisão com o player
        StartCoroutine(AttackColliderActivation());
    }

    private IEnumerator AttackColliderActivation()
    {
        warningBoxCollider.enabled = true;

        isPreparingAttack = true;
        meshRenderer.enabled = true;
        yield return new WaitForSeconds(preparingTime);
        meshRenderer.enabled = false;
        isPreparingAttack = false;
        
        damagingBoxCollider.enabled = true;
        yield return new WaitForSeconds(damagingTime);
        damagingBoxCollider.enabled = false;
        
        warningBoxCollider.enabled = false;
    }

    internal void InterruptAttack()
    {
        StopCoroutine(AttackColliderActivation());
        isPreparingAttack = false;
        meshRenderer.enabled = false;
        warningBoxCollider.enabled = false;
    }
}
