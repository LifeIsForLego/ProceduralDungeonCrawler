using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSwitch : MonoBehaviour
{
    public Camera MainCamera;
    public Camera MapCamera;
    private bool MapIsHeld = false;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.M)) //Checks for if the M key is held
        {
            MapIsHeld = true;
        }
        else if (Input.GetKey(KeyCode.M) == false) //Checks for if the M key is not held
        {
            MapIsHeld = false;
        }
        if (MapIsHeld == true)
        {
            MapView(); //calls the MapView method
        }
        else if (MapIsHeld == false)
        {
            MainView(); //Calls the MainView method
        }
    }

    public void MapView() //enables the map camera and disables the main camera
    {
        MainCamera.enabled = false;
        MapCamera.enabled = true;
    }

    public void MainView() //enables the main camera and disables the map camera
    {
        MainCamera.enabled = true;
        MapCamera.enabled = false;
    }
}
