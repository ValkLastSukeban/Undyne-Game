using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private NavMeshAgent navMeshAgent = null;
    [SerializeField] private float rotationSpeed = 10f;

    public void MoveTo(Vector3 _targetPosition)
    {
        navMeshAgent.isStopped = false;
        navMeshAgent.SetDestination(_targetPosition);
    }

    public void RotateTowards(Vector3 _target){
        //_target = new Vector3(_target.x, transform.position.y, _target.z);
        _target = _target - transform.position;
        transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, _target, rotationSpeed * Time.deltaTime, 1f));
    }

    public void StopMoving()
    {
        navMeshAgent.isStopped = true;
    }

    // private float ActualDistanceFromPlayer => GetMyPosition() - GetPlayerPosition();
    // private float GetPlayerPosition()
    // {
    //     return Player.Instance.transform.position.x * Player.Instance.transform.position.x
    //     + Player.Instance.transform.position.z * Player.Instance.transform.position.z;
    // }
    // private float GetMyPosition()
    // {
    //     return gameObject.transform.position.x * gameObject.transform.position.x
    //     + gameObject.transform.position.z * gameObject.transform.position.z);
    // }
}
