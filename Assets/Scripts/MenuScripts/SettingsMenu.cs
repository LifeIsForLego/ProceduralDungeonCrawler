using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsMenu : MonoBehaviour
{
    public void SettingsOpen()
    {
        SceneManager.LoadScene("SettingsMenu");
        //Loads the settings menu
    }
}
