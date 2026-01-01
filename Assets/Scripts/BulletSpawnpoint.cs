using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletSpawnpoint : MonoBehaviour
{
    public GameObject bullet;
    public GameObject player;

    private bool lftMousePressed = false;

    public Quaternion bulletRotation;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player"); //Sets player to reference the player game object
    }

    private void Update()
    {
        lftMousePressed = Input.GetMouseButtonDown(0);
        //Variable is set to true when the left mouse button is pressed
        if (lftMousePressed == true) //checks if the lftMousePressed variable is true
        {
            SpawnBullet(); //Calls the SpawnBullet method
        }
    }
    public void SpawnBullet()
    {
        bulletRotation = player.transform.rotation; //Sets the bulletRotation variable equal to the player object's rotation
        Instantiate(bullet, transform.position, bulletRotation);
        //Instantiates a bullet object at the spawnpoint's location with the player's rotation
    }
}
