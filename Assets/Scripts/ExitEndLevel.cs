using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitEndLevel : MonoBehaviour
{
    public GameObject player; //reference to to player

    private void OnTriggerStay2D(Collider2D other) //Triigers on collision
    {
        player = GameObject.FindGameObjectWithTag("Player"); //set the referecne to the player object
        if (other.gameObject == player) //Checks if the object collided with matches the 'player'
        {
            SceneManager.LoadScene("LevelMenu"); //loads the levelMenu scene
        }
    }
}
