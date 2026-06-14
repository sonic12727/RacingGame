using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Goodki : MonoBehaviour
{
    public AudioSource audioSource;
    private bool musicStarted = false;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) && !musicStarted)
        {
            audioSource.Play();
            musicStarted = true;
        }
    }
}
