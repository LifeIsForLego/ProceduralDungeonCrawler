using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public bool gameHasEnded = false;   //Boolean variable that prevents the methods from being run twice
    public float restartDelay = 0.5f;

    public void Endgame()
    {
        if (gameHasEnded == true)
        {
            gameHasEnded = false;
            Debug.Log("Game Over"); //Outputs 'Game Over' into the console
            Invoke("Restart", restartDelay); //Executes Restart after x time has passed
        }
    }

    void Restart()
    {
        //Loads the game over scene
        SceneManager.LoadScene("GameOverMenu");
    }

}
