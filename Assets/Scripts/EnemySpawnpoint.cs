using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class EnemySpawnpoint : MonoBehaviour
{
    public EnemyList enemyList; //Reference to the enemyList Array
    private bool hasSpawned = false;
    public float waitTime = 4f;
    public int rand;

    // Start is called before the first frame update
    void Start()
    {
        enemyList = GameObject.FindGameObjectWithTag("EnemyList").GetComponent<EnemyList>();
        Invoke ("SpawnEnemy", 1f);
    }

    void SpawnEnemy()
    {
        rand = Random.Range(0, 2);  //Sets rand to a random number between 0 and 2
        if (hasSpawned == false && rand == 0)
        {
            //Spawns the enemy prefab at position 0 in the enemyList array
            //at the position of the object this script is attatched to
            Instantiate(enemyList.enemies[0], transform.position, Quaternion.identity);
            hasSpawned = true;
            Destroy(gameObject, waitTime); //Destroys the object this script is attatched to after 4 seconds
        }
    }
}
