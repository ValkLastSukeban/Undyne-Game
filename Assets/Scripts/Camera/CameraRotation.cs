using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraRotation : MonoBehaviour
{
    [SerializeField] private Vector3 rotationA = Vector3.zero;
    private Quaternion quaternionA;
    [SerializeField] private Vector3 rotationB = Vector3.zero;
    private Quaternion quaternionB;
    [SerializeField] private float speed = 1f;
    [SerializeField] private float rotatingTime = 5f;
    private Quaternion quaternionToRotateTowards;

    void Start()
    {
        quaternionA = Quaternion.Euler(rotationA);
        quaternionB = Quaternion.Euler(rotationB);
        quaternionToRotateTowards = quaternionB;
        StartCoroutine(RotateForGivenTime());
    }

    // Update is called once per frame
    void Update()
    {
        transform.rotation = Quaternion.RotateTowards(transform.rotation, quaternionToRotateTowards, speed * Time.deltaTime);
    }

    private IEnumerator RotateForGivenTime()
    {
        yield return new WaitForSeconds(rotatingTime);
        this.enabled = false;
    }

}
