using UnityEngine;

public class Wheel : MonoBehaviour
{
    public Transform wheelMesh;
    public float rotationSpeed = 200f;
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponentInParent<Rigidbody>();
    }

    private void Update()
    {
        if (rb == null || wheelMesh == null) return;
        float forwardSpeed = transform.InverseTransformDirection(rb.velocity).z;
        float rotationAmount = forwardSpeed * rotationSpeed * Time.deltaTime;
        wheelMesh.Rotate(Vector3.right, rotationAmount);
    }
}
