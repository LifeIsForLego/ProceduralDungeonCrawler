using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RoomSpawnPoints : MonoBehaviour
{
    public int roomDirection;

    private LevelTemplates levelTemplates; //Reference to level templates game object
    private int rand; //Random integer

    private bool roomHasSpawned = false; //Boolean that will control whether rooms can spawn

    private void Start()
    {
        levelTemplates = GameObject.FindGameObjectWithTag("Rooms").GetComponent<LevelTemplates>(); //Sets the reference to the correct object
        Invoke("SpawnRooms", 0.1f); //Executes the spawnRooms method after 0.1 seconds
    }

    void SpawnRooms()
    {
        if (roomHasSpawned == false) {  //Checks the value of roomHasSpawned
            if (roomDirection == 0) //If statedments are used to find which array a room should be instantiated from
            {
                rand = Random.Range(0, levelTemplates.topRooms.Length); //Sets rand to a random integer based on the array length
                Instantiate(levelTemplates.topRooms[rand], transform.position, levelTemplates.topRooms[rand].transform.rotation);
                //Instantiates a room prefab using the arrays stored in LevelTemplates
                roomHasSpawned = true; //HasSpawned is set to true and prevents more rooms from being instantiated
            }

            if (roomDirection == 1)
            {
                rand = Random.Range(0, levelTemplates.bottomRooms.Length);
                Instantiate(levelTemplates.bottomRooms[rand], transform.position, levelTemplates.bottomRooms[rand].transform.rotation);
                roomHasSpawned=true;
            }

            if (roomDirection == 2)
            {
                rand = Random.Range(0, levelTemplates.leftRooms.Length);
                Instantiate(levelTemplates.leftRooms[rand], transform.position, levelTemplates.leftRooms[rand].transform.rotation);
                roomHasSpawned = true;
            }

            if (roomDirection == 3)
            {
                rand = Random.Range(0, levelTemplates.rightRooms.Length);
                Instantiate(levelTemplates.rightRooms[rand], transform.position, levelTemplates.rightRooms[rand].transform.rotation);
                roomHasSpawned = true;
            }
        }
    }
}
