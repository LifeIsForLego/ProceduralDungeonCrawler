using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseButtons : MonoBehaviour
{
    public GameObject settingsUI;
    //Reference to the settingsUI object

    public void PauseReturn()
    {
        SceneManager.LoadScene("StartMenu");
        //Loads the start menu scene
    }

    public void PauseSettings()
    {
        settingsUI.SetActive(true);
        //Allows the user to interacy with the SettingsUI object
    }

    public void ReloadLevel()
    {
        SceneManager.LoadScene("LevelScene");
        //Loads the level scene
    }
}
