using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementTypes : MonoBehaviour
{
    public static float moveType = 0; //variable set to 0 by defualt

    public void Type1()
    {
        moveType = 0; //Sets the value of moveType
        Debug.Log(moveType); //Outputs a message in the console
    }

    public void Type2()
    {
        moveType = 1; //Sets the value of moveType
        Debug.Log(moveType); //Outputs a message in the console
    }
}
