using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class OpenSettings : MonoBehaviour
{
    public void OpensSettings()
    {
        SceneManager.LoadScene("Level");
    }
}
