using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomDelete : MonoBehaviour
{
    public GameObject cd;

    private void Start()
    {
        cd = GameObject.FindGameObjectWithTag("CollisionDetector");
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == cd)
        {
            Destroy(collision.transform.root.gameObject);
        }
    }
}
