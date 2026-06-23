using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private Vector3 pointA = Vector3.zero;
    [SerializeField] private Vector3 pointB = Vector3.zero;
    [SerializeField] private float speed = 1f;
    [SerializeField] private float movingTime = 5f;
    private Vector3 pointToMoveTowards;
    // Start is called before the first frame update
    void Start()
    {
        pointToMoveTowards = pointB;
        StartCoroutine(MoveForGivenTime());
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, pointToMoveTowards, speed * Time.deltaTime);
    }

    private IEnumerator MoveForGivenTime()
    {
        yield return new WaitForSeconds(movingTime);
        this.enabled = false;
    }

}
