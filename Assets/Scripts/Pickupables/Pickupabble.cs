using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public abstract class Pickupabble : MonoBehaviour
{
    [SerializeField] private float throwForce = 1.0f;
    private Rigidbody m_Rigidbody = null;

    private void Awake(){
        m_Rigidbody = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        GetThrown();
    }
    private void GetThrown()
    {
        m_Rigidbody.AddForce(new Vector3(Random.Range(0,1), 1 * throwForce, Random.Range(0,1)), ForceMode.Impulse);
    }
    public virtual void OnPickupAction(PlayerController _picker)
    {

    }
    private void OnCollisionEnter(Collision _collision)
    {
        if (_collision.gameObject.CompareTag("Player"))
        {
            OnPickupAction(_collision.gameObject.GetComponent<PlayerController>());
        }
    }
}
