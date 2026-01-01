using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddRoomsToList : MonoBehaviour
{
    private LevelTemplates levelTemplates;
    private float startTime;
    private bool addedToList = false;

    private void Awake()
    {
        startTime = Time.time;
        //Sets start time to the time the object that this script is attached to is instantiated
    }

    private void FixedUpdate()
    {
        if((Time.time - startTime) > 0.1 && addedToList == false) //Checks if room prefab was just instantiated or not
        {
            levelTemplates = GameObject.FindGameObjectWithTag("Rooms").GetComponent<LevelTemplates>();
            //Sets the reference to the LevelTemplates object
            levelTemplates.roomList.Add(this.gameObject); //Adds this game object to the roomList list in LevelTemplates
            addedToList = true; //prevents the room from being added to the list multiple times
        }
    }
}
