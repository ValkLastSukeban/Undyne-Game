using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateAround : MonoBehaviour
{
    [SerializeField] private float speed = 25f;
    private void Update(){
        transform.Rotate(Vector3.up * speed * Time.deltaTime, Space.World);
    }
}
