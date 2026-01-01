using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;

    private float horizontalInput;
    private float verticalInput;
    private bool shiftHeld = false;

    public float speed;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        speed = speed + LevelMenuButtons.speedInc;
    }

    // Update is called once per frame
    void Update()
    {
        //Returns true as long as left shift is held down
        shiftHeld = Input.GetKey(KeyCode.LeftShift) | Input.GetKey(KeyCode.RightShift);

        //sets each variable to the input along each axis
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        FaceMouse();
    }

    private void FixedUpdate()
    {
        if(MovementTypes.moveType == 0)
        {
            if (shiftHeld == false)
            {
                //adds velocity to the player in the direction it is facing
                rb.velocity = (transform.right * horizontalInput * speed + transform.up * verticalInput * speed);
            }
            else
                rb.velocity = (transform.right * horizontalInput * speed * 2 + transform.up * verticalInput * speed * 2);
        }

        else if(MovementTypes.moveType == 1)
        {
            if (shiftHeld == false)
            {
                //adds velocity to the player
                rb.velocity = new Vector2(horizontalInput * speed, verticalInput * speed);
            }
            else
                rb.velocity = new Vector2(horizontalInput * speed * 2, verticalInput * speed * 2);
        }

    }

    //Rotates the player to face the mouse
    void FaceMouse()
    {
        //Creates a 2D vector and stores it as the mouse position on screen through the main camera 
        Vector2 mousePosition = Input.mousePosition;
        mousePosition = Camera.main.ScreenToWorldPoint(mousePosition);

        //Creates a 2D vector that finds the direction of the mouse releative to the player
        Vector2 direction = new Vector2(mousePosition.x - transform.position.x, mousePosition.y - transform.position.y);
        transform.up = direction;  //Sets the front of the player equal to the mouse direction, changing its rotation
    }
}
