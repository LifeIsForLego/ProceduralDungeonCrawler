using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    private bool escPressed = false;
    public float escNum = 0;

    public GameObject pauseUI;
    public PauseButtons pauseButtons;

    private void Update()
    {
        escPressed = Input.GetKeyDown(KeyCode.Escape); //Sets variable to true when escape is pressed
        if (escPressed == true)
        {
            escNum = escNum + 1; //increases the value of escNum
            if (escNum%2 == 0) //Performs a modulus function on escNum
            {
                pauseButtons.settingsUI.SetActive(false); //Deactivates the settingsUI object
                Unpause();
            }

            if (escNum % 2 != 0)
            {
                Pause();
            }
        }
    }

    public void Pause()
    {
        pauseUI.SetActive(true); //allows the user to interact with the pauseUI object
    }

    public void Unpause()
    {
        pauseUI.SetActive(false); //Prevents user interaction with the pauseUI object
    }
}
