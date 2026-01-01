using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomSpawnPoint : MonoBehaviour
{
    public int openingDirection;

    private RoomTemplates roomTemplates;
    private int rand;
    private bool hasSpawned = false;

    public float waitTime = 4f;

    private void Start()
    {
        //Destroys the Game Object this script is attatched to after 'waitTime' seconds
        Destroy(gameObject, waitTime);
        roomTemplates = GameObject.FindGameObjectWithTag("Rooms").GetComponent<RoomTemplates>();
        //Executes the spawnRooms method
        Invoke ("SpawnRooms", 0.1f);
    }

    void SpawnRooms()
    {
        if (hasSpawned == false)
        {
            if (openingDirection == 1)  //Spawns a room with a bottom door
            {
                rand = Random.Range(0, roomTemplates.bottomDoors.Length);
                Instantiate(roomTemplates.bottomDoors[rand], transform.position, roomTemplates.bottomDoors[rand].transform.rotation);
            }

            else if (openingDirection == 2) //Spawns a room with a top door
            {
                rand = Random.Range(0, roomTemplates.topDoors.Length);
                Instantiate(roomTemplates.topDoors[rand], transform.position, roomTemplates.topDoors[rand].transform.rotation);
            }

            else if (openingDirection == 3) //Spawns a room with a left door
            {
                rand = Random.Range(0, roomTemplates.leftDoors.Length);
                Instantiate(roomTemplates.leftDoors[rand], transform.position, roomTemplates.leftDoors[rand].transform.rotation);
            }

            else if (openingDirection == 4) //Spawns a room with a right door
            {
                rand = Random.Range(0, roomTemplates.rightDoors.Length);
                Instantiate(roomTemplates.rightDoors[rand], transform.position, roomTemplates.rightDoors[rand].transform.rotation);
            }

            hasSpawned = true;
        }
    }

    //Executes when a collision is detected
    void OnTriggerEnter2D(Collider2D other)
    {
        //sets roomTemplates to the GameObject RoomTemplates
        roomTemplates = GameObject.FindGameObjectWithTag("Rooms").GetComponent<RoomTemplates>();

        //Checks if the thing being collided with is a SpawnPoint
        if (other.CompareTag("SpawnPoint"))
        {
            //Checks if both spawn points have the hasSpawned variable set to false
            if (other.GetComponent<RoomSpawnPoint>().hasSpawned == false && hasSpawned == false)
            {
                //Spawns the closedRoom in the position of the spawn point
                Instantiate(roomTemplates.closedRoom, transform.position, Quaternion.identity);
                Destroy(gameObject);
            }

            hasSpawned = true;
        }
    }

}
