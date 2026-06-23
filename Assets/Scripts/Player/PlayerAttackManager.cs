using System.Collections;
using UnityEngine;

public class PlayerAttackManager : MonoBehaviour
{
    [SerializeField] private Transform rightHand = null;
    [SerializeField] private Weapon equippedWeapon = null;
    [SerializeField] private LimitBreakerUI limitBreakerUI = null;
    public Weapon EquippedWeapon => equippedWeapon;
    public bool IsLimitBreakerFullGauge => limitBreakerUI.IsFullGauge ? true : false;

    internal void Initialize()
    {
        SetupWeapon();
    }

    private void SetupWeapon()
    {
        equippedWeapon.SetAttackParent(gameObject.transform);
        equippedWeapon.transform.SetPositionAndRotation(rightHand.position, Quaternion.Euler(60, 30, 0));
        equippedWeapon.transform.SetParent(rightHand);
    }

    internal void Attack()
    {
        StartCoroutine(equippedWeapon.DoWeaponAttackNumber(equippedWeapon.AttackNumber));
    }

    internal void OnFinishedAttacking()
    {
        //Aumentar o contador de especial
        // limitBreakerUI.IncreaseGauge(equippedWeapon.GetDamageDone(equippedWeapon.AttackNumber));

        //Gerenciar o número do ataque atual para a próxima animação de ataque
        equippedWeapon.PrepareNextAttack();
    }

    public void LimitBreakAttack()
    {
        StartCoroutine(LimitBreakerAttackCorroutine());
    }

    private IEnumerator LimitBreakerAttackCorroutine()
    {
        //Esvaziar barra de limit break
        limitBreakerUI.EmptyGauge();

        //Ativar o boxCollider do ataque atual usando a pontuação do minigame como multiplicador de dano.
        yield return StartCoroutine(equippedWeapon.DoLimitBreakAttack());

        //Aumentar o contador de especial
        limitBreakerUI.IncreaseGauge(equippedWeapon.GetDamageDone(equippedWeapon.AttackNumber));
    }

    
}
