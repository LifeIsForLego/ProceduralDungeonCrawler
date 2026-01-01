using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionDetector : MonoBehaviour
{
    public float startTime;
    public int roomDirection; //integer references the direction of the room that attemptetd to instantiate

    private bool wallHasSpawned = false; //Boolean prevents multiple walls from being instantiated

    private LevelTemplates levelTemplates;

    private void Awake()
    {
        startTime = Time.time;
        levelTemplates = GameObject.FindGameObjectWithTag("Rooms").GetComponent<LevelTemplates>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    //Checks to see if the room has collided with an object
    {
        if((Time.time - startTime) < 0.1) //Checks to see if the room has just been instantiated
        {
            Destroy(this.gameObject); //Destroys the game object that this script is attatched to
            WallSpawn(); //Calls the wallSpawn method
        }
    }

    public void WallSpawn()
    {
        if(wallHasSpawned == false) //Used to prevent more than one wall from being instantiated
        {
            if (roomDirection == 0) //referecnes the direction of the instantiated room
            {
                Instantiate(levelTemplates.walls[0], transform.position, levelTemplates.walls[0].transform.rotation);
                //Instantiates the relevant wall prefab based on the value of roomDirection
                wallHasSpawned = true; //Prevents more walls from being instantiated
            }

            if (roomDirection == 1)
            {
                Instantiate(levelTemplates.walls[1], transform.position, levelTemplates.walls[1].transform.rotation);
                wallHasSpawned = true;
            }

            if (roomDirection == 2)
            {
                Instantiate(levelTemplates.walls[2], transform.position, levelTemplates.walls[2].transform.rotation);
                wallHasSpawned = true;
            }

            if (roomDirection == 3)
            {
                Instantiate(levelTemplates.walls[3], transform.position, levelTemplates.walls[3].transform.rotation);
                wallHasSpawned = true;
            }
        }
    }
}
