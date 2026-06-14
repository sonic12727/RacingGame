using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Avariika : MonoBehaviour
{
    public Light emergencyLight; // Переименовали, чтобы избежать конфликтов
    private float curTime = 0;

    void Start()
    {
        curTime = Time.time;
    }

    void Update()
    {
        curTime += Time.deltaTime;
        if (curTime >= 1)
        {
            emergencyLight.enabled = !emergencyLight.enabled;
            curTime = 0;
        }
    }
}
