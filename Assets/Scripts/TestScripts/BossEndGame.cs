using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossEndGame : MonoBehaviour
{
    public GameObject player;

    public AudioSource audioSource;
    public AudioClip clip;

    private float delay = 2f;

    private void OnTriggerStay2D(Collider2D other)
    {
        //if the player collides with the boss, an audiofile is played and the boss is destroyed
        player = GameObject.FindGameObjectWithTag("Player");
        if (other.gameObject == player)
        {
            audioSource.PlayOneShot(clip);
            Destroy(gameObject, delay);
            SceneManager.LoadScene("LevelMenu");
        }
    }

}
