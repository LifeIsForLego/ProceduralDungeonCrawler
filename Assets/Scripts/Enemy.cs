using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed;
    public float radius;
    public float angle;
    public float maxAngle;

    public bool canSeePlayer;

    private LayerMask playerMask;

    private Rigidbody2D rb;
    private GameObject player;

    public float enemyHP;

    // Start is called before the first frame update
    void Start()
    {
        speed = 3.5f; //sets the spped variable
        rb = GetComponent<Rigidbody2D>(); //sets rb to referecne the enemy's rigidbody component
        playerMask = LayerMask.GetMask("Player"); //sets playerMask to the layer mask of 'player'
        StartCoroutine(FOVRoutine()); //Starts executing the FOVRoutine coroutine
        player = GameObject.FindGameObjectWithTag("Player"); //sets the reference to the player object

        enemyHP = Random.Range(3, 5); //randomises the enemy's hp value
    }

    private void FixedUpdate()
    {
        if (canSeePlayer == true)
        {
            float playerDistance = Vector2.Distance(transform.position, player.transform.position); //gets the distance from the player
            Vector2 playerDirection = (player.transform.position - transform.position).normalized; //gets the direction to the player
            if (playerDistance >= 1.1f)
            {
                rb.velocity = playerDirection * speed; //gives the enemy object velocity in the direction of the player object.
            }
        }
    }

    private IEnumerator FOVRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(0.2f); //sets the value of wait as 0.2

        while (true)
        {
            yield return wait; //returns this method after 0.2 seconds to create a loop
            FOVCheck(); //calls FOVCheck
        }
    }

    private void FOVCheck()
    {
        //Uses overlaop circle to find the player within a radius
        Collider2D[] rangeChecks = Physics2D.OverlapCircleAll(transform.position, radius, playerMask);
        //Ensures that the collider doesn't interact with the enemy
        if (rangeChecks.Length != 0)
        {
            Transform target = rangeChecks[0].transform;
            Vector2 targetDirection = (target.position - transform.position).normalized;
            //Gets target direction
            float targetDistance = Vector2.Distance(transform.position, target.position);
            //Gets the distance to a target
            angle = Vector2.Angle(targetDirection, transform.forward);
            //gets the angle based on the enemy's direction

            if (angle < maxAngle / 2)
            {
                //Sends out a raycast to the target and if the raycast is true, canSeePlayer is set to true
                if (Physics2D.Raycast(transform.position, targetDirection, targetDistance, playerMask))
                {
                    canSeePlayer = true;
                }

                else
                {
                    canSeePlayer = false;
                }
            }

            else if (canSeePlayer == true)
            {
                canSeePlayer = false;
            }

        }
    }

    private void OnTriggerEnter2D(Collider2D collision) //triggers on a collision
    {
        if (collision.gameObject.tag == "Bullet") //checks the tag of the colliding object
        {
            enemyHP = enemyHP - (1 + LevelMenuButtons.damageInc); //reduces the value of enemyHP
            if (enemyHP <= 0)
            {
                Destroy(gameObject); //destroys the enemy instance if its HP is 0
            }
        }
    }
}
