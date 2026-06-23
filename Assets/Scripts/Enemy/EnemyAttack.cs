using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyAttack : MonoBehaviour
{
    [SerializeField] private float damage = 1f;
    [SerializeField] private float cooldown = 2f;
    [SerializeField] private float range = 1f;
    private bool isReady;

    internal float Damage => damage;
    internal bool IsReady => isReady;

    private void OnEnable()
    {
        StartCoroutine(Cooldown());
    }

    private IEnumerator Cooldown(){
        isReady = false;
        yield return new WaitForSeconds(cooldown);
        isReady = true;
    }

    internal bool IsInRange(Vector3 targetDistance)
    {
        if (Vector3.Distance(transform.position, targetDistance) < range)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    internal virtual void Attack(Vector3 targetPosition)
    {
        StartCoroutine(Cooldown());
    }
}
