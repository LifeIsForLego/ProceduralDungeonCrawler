using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class LevelTemplates : MonoBehaviour
{
    public GameObject[] topRooms; //Arrays for storing room prefabs
    public GameObject[] bottomRooms;
    public GameObject[] leftRooms;
    public GameObject[] rightRooms;

    public GameObject[] walls; //array for storing wall prefabs

    public List<GameObject> roomList; //creates a public list

    public float waitTime; //float that will decrease with time
    private bool spawnedExit; //Boolean that controls whether the exit can be instantiated
    public GameObject exit; //reference to the exit object

    private void Start()
    {
        exit = GameObject.FindGameObjectWithTag("Exit"); //sets the reference to the exit game object
    }

    private void Update()
    {
        if (waitTime <= 0 && spawnedExit == false) //Checks to see if the value for waitTime is less than 0 and the bool is false
        {
            exit.transform.position = roomList[roomList.Count - 1].transform.position;
            //Instantiates the exit object at the position of the last element in the list
            spawnedExit = true; //prevents more exits from instanitating
        }

        else
        {
            waitTime -= Time.deltaTime; //decreases the value for waitTime by the amount of time that has passed
        }
    }
}
