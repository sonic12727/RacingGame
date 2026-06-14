using UnityEngine;

public class Trafic_Controller : MonoBehaviour
{
    public Transform[] waypoints;
    public float moveSpeed = 10f;
    public float rotationSpeed = 5f;
    public float detectionRadius = 20f;

    private int currentWaypointIndex = 0;
    private bool isStopped = true;

    private void FixedUpdate()
    {
        if (isStopped)
        {
            if (IsCarNearby()) isStopped = false;
        }
        else
        {
            MoveTowardsWaypoint();
        }
    }

    private bool IsCarNearby()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, detectionRadius);
        foreach (Collider col in colliders)
        {
            if (col.gameObject.CompareTag("Car")) return true;
        }
        return false;
    }

    private void MoveTowardsWaypoint()
    {
        if (currentWaypointIndex >= waypoints.Length) return;

        Vector3 targetPosition = waypoints[currentWaypointIndex].position;
        Vector3 moveDirection = targetPosition - transform.position;
        moveDirection.y = 0;

        if (moveDirection.magnitude > 1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
        }
        else
        {
            currentWaypointIndex++;
        }
    }
}
