using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private List<WeaponAttack> attackList = new List<WeaponAttack>(3);
    [SerializeField] private WeaponLimitBreaker limitBreaker = null;
    [SerializeField] private float movementImpulse = 2f;
    [SerializeField] private float attacksPerSecond = 1f;
    private int attackNumber = 0;
    internal float MovementImpulse => movementImpulse;
    internal float AttackSpeed => attacksPerSecond;
    internal int AttackNumber => attackNumber;

    internal IEnumerator IncreaseAttackSpeed(float _attackSpeed, float _time)
    {
        attacksPerSecond += _attackSpeed;
        yield return new WaitForSeconds(_time);
        attacksPerSecond -= _attackSpeed;
    }
    internal IEnumerator DecreaseAttackSpeed(float _attackSpeed, float _time){
        attacksPerSecond -= _attackSpeed;
        yield return new WaitForSeconds(_time);
        attacksPerSecond += _attackSpeed;
    }

    internal void SetAttackParent(Transform _parent) //Para que os colisores não se mexam junto com o corpo do modelo
    {
        foreach (WeaponAttack attack in attackList)
        {
            attack.transform.SetParent(_parent);
        }
        limitBreaker.transform.SetParent(_parent);
    }

    internal IEnumerator DoWeaponAttackNumber(int _attackNumber)
    {
        attackList[_attackNumber].ExecuteAttack();
        
        //Divide-se pelo valor do ataque speed para aumentar ou diminuir o tempo de espera dependendo da velocidade de ataque
        yield return new WaitForSeconds(1 / attacksPerSecond);
    }

    internal IEnumerator DoLimitBreakAttack()
    {
        //esperar até o tempo do limitbreaker finaliza-lo
        yield return new WaitForSeconds(limitBreaker.timeActivated);
    }

    internal float GetDamageDone(int _attackNumber)
    {
        return attackList[_attackNumber].DamageDone;
    }

    internal void PrepareNextAttack()
    {
        attackNumber++;
        if (attackNumber >= attackList.Count)
        {
            ResetAttackNumber();
        }
    }
    
    private void ResetAttackNumber()
    {
        attackNumber = 0;
    }
}
