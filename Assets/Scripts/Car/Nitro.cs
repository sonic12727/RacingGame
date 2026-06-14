using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class Nitro : MonoBehaviour
{
    public float nitroSpeed = 90f;
    public float normalSpeed = 70f;
    public float nitroMoveSpeed = 65f;
    public float normalMoveSpeed = 40f;
    public Slider nitroSlider;
    public GameObject[] nitroObjects;
    public float nitroDuration = 5f;

    [Header("VR Input")]
    public InputActionProperty nitroAction; // Кнопка активации нитро

    private bool isNitroActive = false;
    private float targetSpeed;
    private float targetMoveSpeed;
    private float nitroValue = 1f;
    private float nitroTimer = 0f;
    private CarController carController;

    private void Start()
    {
        carController = GetComponent<CarController>();
        targetSpeed = carController.MaxSpeed;
        targetMoveSpeed = carController.MoveSpeed;
        if (nitroSlider != null) nitroSlider.value = nitroValue;
    }

    private void Update()
    {
        bool isNitroPressed = nitroAction.action != null ? nitroAction.action.ReadValue<float>() > 0.1f : Input.GetKey(KeyCode.LeftShift);
        bool isNitroReleased = nitroAction.action != null ? nitroAction.action.ReadValue<float>() <= 0.1f : Input.GetKeyUp(KeyCode.LeftShift);

        if (isNitroPressed && !isNitroActive && nitroValue > 0f)
        {
            isNitroActive = true;
            targetSpeed = nitroSpeed;
            targetMoveSpeed = nitroMoveSpeed;
            ActivateNitroObjects();
            nitroTimer = nitroDuration;
        }

        if ((isNitroReleased || nitroValue <= 0f || nitroTimer <= 0f) && isNitroActive)
        {
            DeactivateNitro();
        }

        if (isNitroActive)
        {
            nitroValue -= Time.deltaTime / nitroDuration;
            if (nitroSlider != null) nitroSlider.value = nitroValue;
            nitroTimer -= Time.deltaTime;

            if (nitroValue <= 0f || nitroTimer <= 0f)
            {
                nitroValue = 0f;
                DeactivateNitro();
            }
        }

        carController.MaxSpeed = Mathf.Lerp(carController.MaxSpeed, targetSpeed, Time.deltaTime * 5f);
        carController.MoveSpeed = Mathf.Lerp(carController.MoveSpeed, targetMoveSpeed, Time.deltaTime * 5f);
    }

    private void DeactivateNitro()
    {
        isNitroActive = false;
        targetSpeed = normalSpeed;
        targetMoveSpeed = normalMoveSpeed;
        DeactivateNitroObjects();
    }

    private void ActivateNitroObjects()
    {
        foreach (GameObject obj in nitroObjects) if (obj != null) obj.SetActive(true);
    }

    private void DeactivateNitroObjects()
    {
        foreach (GameObject obj in nitroObjects) if (obj != null) obj.SetActive(false);
    }
}
