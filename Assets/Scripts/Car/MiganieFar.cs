using UnityEngine;

public class MiganieFar : MonoBehaviour
{
    public Light Headlight;
    void Start()
    {
        InvokeRepeating("ToggleLight", 0.5f, 0.5f);
    }
    void ToggleLight()
    {
        if (Headlight != null) Headlight.enabled = !Headlight.enabled;
    }
}
