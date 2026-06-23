using UnityEngine;

public class WeaponAttack : MonoBehaviour
{
    [SerializeField] private float _attackDamage = 1f;
    [SerializeField] private float framesBeforeActivation = 5f;
    [SerializeField] private float framesAfterActivation = 5f;
    [SerializeField] private AudioSource audioSource = null;
    [SerializeField] private AudioClip audioEffect = null;
    [SerializeField] private ParticleSystem visualEffect = null;
    private float damageDone = 0f;

    internal float TimeBeforeAttack => framesBeforeActivation / 60; //Divido por frames por segundo para transformar em tempo.
    internal float TimeAfterActivation => framesAfterActivation / 60;
    internal float DamageDone => damageDone;
    internal void SetAttackDamage(float _newValue) => _attackDamage = _newValue;
    internal void ExecuteAttack()
    {
        ResetDamageDone();
        PlayVFX();
        PlaySFX();
    }

    private void ResetDamageDone()
    {
        damageDone = 0f;
    }

    private void PlayVFX()
    {
        if (visualEffect != null)
        {
            visualEffect.Play();
        }
    }

    private void PlaySFX()
    {
        if (audioSource != null && audioEffect != null)
        {
            audioSource.clip = audioEffect;
            audioSource.pitch = Random.Range(0.8f, 1.2f);
            audioSource.Play();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyHealth>().TakeDamage(_attackDamage);
            damageDone += _attackDamage;
        }
        else if (other.CompareTag("Projectile"))
        {
            other.GetComponent<Projectile>().Repel(transform.rotation);
        }
        else if (other.CompareTag("Destructable"))
        {
            other.GetComponent<ObjectHealth>().TakeDamage(_attackDamage);
        }
    }
}
