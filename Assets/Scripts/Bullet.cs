using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        rb.velocity = (transform.up * speed); //adds velocity to the bullet object
    }

    private void OnTriggerEnter2D(Collider2D collision) //Trigger when a collision is detected
    {
        Destroy(gameObject); //destroys the game obejct
    }
}
