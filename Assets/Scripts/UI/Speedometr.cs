using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Speedometr : MonoBehaviour
{
    public Rigidbody target;
    public float maxSpeed = 100.0f;
    public float minSpeedArrowAngle = 0f;
    public float maxSpeedArrowAngle = -180f;

    public Text speedLabel;
    public RectTransform arrow;

    private float speed = 0.0f;
    private bool isStarted = false;
    private Vector3 prevPosition;

    private void Start()
    {
        if (target != null) prevPosition = target.transform.position;
    }

    private IEnumerator SpeedTest()
    {
        isStarted = true;
        Vector3 currentPosition = target.transform.position;
        speed = Vector3.Distance(currentPosition, prevPosition) * 3.6f;
        yield return new WaitForSeconds(0.1f);
        prevPosition = currentPosition;
        isStarted = false;
    }

    private void Update()
    {
        if (!isStarted && target != null)
        {
            StartCoroutine(SpeedTest());
        }

        if (speedLabel != null)
            speedLabel.text = ((int)speed).ToString();

        if (arrow != null)
        {
            float speedRatio = speed / maxSpeed;
            float targetAngle = Mathf.Lerp(minSpeedArrowAngle, maxSpeedArrowAngle, speedRatio);
            arrow.localRotation = Quaternion.Euler(0, 0, targetAngle);
        }
    }
}
