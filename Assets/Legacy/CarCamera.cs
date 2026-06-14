using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarCamera : MonoBehaviour
{
    public Transform car;
    public Vector3 offset;
    public float followSpeed = 5f;

    private void Start()
    {
        offset = transform.position - car.position;
    }

    private void LateUpdate()
    {
        Vector3 targetPosition = car.position + offset;
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);
    }
}
