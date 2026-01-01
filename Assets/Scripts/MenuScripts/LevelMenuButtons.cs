using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelMenuButtons : MonoBehaviour
{
    static public int healthInc = 0; //Static variables persist between scenes
    static public float speedInc = 0;
    static public float damageInc = 0;

    public void IncreaseHealth()
    {
        healthInc = healthInc + 10; //Increases the variable's value
        SceneManager.LoadScene("LevelScene");
        //Loads the level scene
    }

    public void IncreaseDamage()
    {
        damageInc = damageInc + 0.5f; //Increases the variable's value
        SceneManager.LoadScene("LevelScene");
    }

    public void IncreaseSpeed()
    {
        speedInc = speedInc + 0.5f; //Increases the variable's value
        SceneManager.LoadScene("LevelScene");
    }
}
