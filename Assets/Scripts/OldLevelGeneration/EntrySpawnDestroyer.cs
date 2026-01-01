using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntrySpawnDestroyer : MonoBehaviour
{
    public GameObject player;

    private void OnTriggerEnter2D(Collider2D other)
    {
        //Destroys any game object that touches what this script is attatched to except the player
        if (other.gameObject != player)
        {
            Destroy(other.gameObject);
        }
    }
}
