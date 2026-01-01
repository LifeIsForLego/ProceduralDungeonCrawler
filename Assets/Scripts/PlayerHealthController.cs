using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerHealthController : MonoBehaviour
{
    public float health; //health value
    public GameManager gameManager; //reference to game managr script

    public TextMeshProUGUI healthText; //referecne to health text game object

    private void Start()
    {
        gameManager = gameObject.AddComponent<GameManager>();
        health = 100 + LevelMenuButtons.healthInc; //Set the value for health
        healthText.SetText("HP: " + health.ToString("0")); //Alters the text of the health text game object
    }

    private void OnCollisionStay2D(Collision2D collision) //Triggered while collision is occuring
    {
        if(collision.gameObject.tag == "BasicEnemy") //Checks if the colliding object has a specific tag
        {
            health = health - 0.33333334f; //reduces health every time the method is run
            Debug.Log(health);
            healthText.SetText("HP: " + health.ToString("0")); //alters the text of the health text object
        }

        if (health <= 0) //Checks the value of health
        {
            gameManager.gameHasEnded = true;
            gameManager.GetComponent<GameManager>().Endgame(); //Calls the endGame method
        }
    }
}
