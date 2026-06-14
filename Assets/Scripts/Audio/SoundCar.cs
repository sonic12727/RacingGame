using UnityEngine;
using UnityEngine.InputSystem;

public class SoundCar : MonoBehaviour
{
    public AudioSource engineRunningAudioSource;
    public InputActionProperty throttleAction;

    void Start()
    {
        if (engineRunningAudioSource != null)
        {
            engineRunningAudioSource.loop = true;
            engineRunningAudioSource.Play();
        }
    }

    void Update()
    {
        float throttle = throttleAction.action != null ? throttleAction.action.ReadValue<float>() : 0f;
        if (engineRunningAudioSource != null)
        {
            // Изменяем высоту звука (Pitch) в зависимости от газа
            engineRunningAudioSource.pitch = Mathf.Lerp(0.8f, 2.0f, throttle);
        }
    }
}
