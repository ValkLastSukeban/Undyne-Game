using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class Teleporter : MonoBehaviour
{
    [SerializeField] private Transform teleportPoint = null;
    private SphereCollider _triggerArea;

    private void Awake()
    {
        _triggerArea = GetComponent<SphereCollider>();
    }

    private void Start()
    {
        if (!_triggerArea.isTrigger)
        {
            _triggerArea.isTrigger = true;
            Debug.Log("Set " + gameObject.name + " collider to trigger in the editor");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Teleport(other.gameObject);
        }
    }

    private void Teleport(GameObject teleported)
    {
        teleported.transform.position = teleportPoint.position;
    }
}
