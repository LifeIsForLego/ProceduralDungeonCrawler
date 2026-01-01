using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class RoomTemplates : MonoBehaviour
{
    public GameObject[] bottomDoors;
    public GameObject[] topDoors;
    public GameObject[] leftDoors;
    public GameObject[] rightDoors;

    public GameObject closedRoom;

    public List<GameObject> roomList;

    public float waitTime;
    private bool spawnedBoss;
    public GameObject boss;

    private void Update()
    {
        if (waitTime <= 0 && spawnedBoss == false)
        {
            //Spawns the Boss game object in the last room listed in the roomList array
            Instantiate(boss, roomList[roomList.Count - 1].transform.position, Quaternion.identity);
            spawnedBoss = true;
        }

        else
        {
            waitTime -= Time.deltaTime;
        }
    }
}
