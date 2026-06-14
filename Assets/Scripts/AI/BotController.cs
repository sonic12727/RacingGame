using UnityEngine;

public class BotController : MonoBehaviour
{
    public Transform[] waypoints;
    public float movementSpeed = 15f;
    public float rotationSpeed = 5f;
    private int currentWaypointIndex = 0;
    private bool isMoving = true;

    private void Start()
    {
        if (waypoints.Length == 0) isMoving = false;
    }

    private void Update()
    {
        if (!isMoving) return;

        Vector3 targetPosition = waypoints[currentWaypointIndex].position;
        Vector3 moveDirection = targetPosition - transform.position;
        moveDirection.y = 0;

        if (moveDirection.magnitude > 0.5f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, movementSpeed * Time.deltaTime);
        }
        else
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }
    }
}
