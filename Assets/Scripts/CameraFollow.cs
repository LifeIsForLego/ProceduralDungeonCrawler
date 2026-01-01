using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject player;           // Public variable stores a reference to the player game object
    private Vector3 cameraOffset;       // Private variable stores the offset of the camera from the player

    // Start is called before the first frame update
    void Start()
    {
        // Calculates the distance between the camera and the player
        cameraOffset = transform.position - player.transform.position;
    }

    // LateUpdate is called at the end of each frame update, recommended that camera movement is implemented here
    void LateUpdate()
    {
        //Sets the camera position to be the same as the player position but with the added offset
        transform.position = player.transform.position + cameraOffset;
    }
}
