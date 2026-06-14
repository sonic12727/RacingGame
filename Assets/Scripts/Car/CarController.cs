using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    public float MoveSpeed = 50;
    public float MaxSpeed = 15;
    public float Drag = 0.98f;
    public float SteerAngle = 20;
    public float Traction = 1;
    public float GroundRaycastDistance = 1.5f;
    public float Gravity = 9.81f;
    public float turnSpeed = 90f; // Скорость поворота (градусы в секунду)

    [Header("VR Input Actions")]
    public InputActionProperty throttleAction; // Правый триггер (Газ)
    public InputActionProperty steerAction;    // Левый стик (Поворот руля)

    private Vector3 moveForce;
    private Collider carCollider;
    private bool isGrounded;
    private Rigidbody rb; // <-- Добавляем переменную для физического тела

    void Start()
    {
        carCollider = GetComponent<Collider>();
        rb = GetComponent<Rigidbody>(); // <-- Находим Rigidbody при старте
    }

    void Update()
    {
        // 1. Считываем ввод с клавиатуры (WASD / Стрелочки)
        float keyboardHorizontal = Input.GetAxis("Horizontal"); // A/D
        float keyboardVertical = Input.GetAxis("Vertical");     // W/S

        // 2. Если VR-контроллеры выдают 0, подставляем значения с клавиатуры
        float finalSteer = keyboardHorizontal;
        float finalThrottle = keyboardVertical;

        // Логика поворота
        if (Mathf.Abs(finalThrottle) > 0.01f)
        {
            float directionModifier = finalThrottle > 0 ? 1f : -1f;
            transform.Rotate(Vector3.up * finalSteer * turnSpeed * directionModifier * Time.deltaTime); // Поворачиваем объект машины вокруг оси Y
        }

        // Логика движения
        if (Mathf.Abs(finalThrottle) > 0.01f)
        {
            moveForce = transform.forward * finalThrottle * 15f; // 15f — базовая скорость для теста
        }
        else
        {
            moveForce = Vector3.zero; // Если ничего не нажато — стоим
        }

        // Логика прижимания
        float verticalVelocity = rb.velocity.y;

        if (isGrounded)
        {
            verticalVelocity = -5f;
        }

        // Применяем обновленную скорость к Rigidbody
        if (rb != null)
        {
            rb.velocity = new Vector3(moveForce.x, verticalVelocity, moveForce.z);
        }

        Debug.Log($"[Car] Газ: {finalThrottle} | Сила движения: {moveForce.magnitude} | На земле: {isGrounded}");

        if (rb != null)
        {
            // Применяем скорость по X и Z, оставляя физику падения по Y
            rb.velocity = new Vector3(moveForce.x, rb.velocity.y, moveForce.z);
        }
    }

    bool CheckCollision()
    {
        Vector3 movementDirection = moveForce.normalized;
        Ray ray = new Ray(transform.position, movementDirection);
        if (Physics.Raycast(ray, out RaycastHit hit, moveForce.magnitude * Time.deltaTime))
        {
            if (hit.collider != carCollider)
            {
                Vector3 reflectionDirection = Vector3.Reflect(moveForce, hit.normal).normalized;
                moveForce = reflectionDirection * moveForce.magnitude * 0.5f;
                return true;
            }
        }
        return false;
    }

    bool CheckGrounded()
    {
        Ray ray = new Ray(transform.position, Vector3.down);
        if (Physics.Raycast(ray, out RaycastHit hit, GroundRaycastDistance))
        {
            if (hit.collider != carCollider) return true;
        }
        return false;
    }
}
