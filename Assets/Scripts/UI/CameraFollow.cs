using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Ссылка на машину (PlayerCar)

    // Смещение камеры: 3 метра вверх (Y), 6 метров назад (Z) относительно жопы машины
    public Vector3 offset = new Vector3(0f, 3f, -6f);
    public float smoothness = 5f; // Плавность следования

    void LateUpdate()
    {
        if (target == null) return;

        // Вычисляем идеальную точку в пространстве позади машины с учетом её текущего поворота
        Vector3 targetPosition = target.TransformPoint(offset);
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothness * Time.deltaTime);
        transform.LookAt(target);
    }
}
