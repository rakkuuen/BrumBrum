using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour {

    int counter = 3;

    public GameObject player;

    public GameObject Laptimer;

    public GameObject checkPoint;

    public GameObject Check2;

    public GameObject Check3;

    public GameObject BallPos;

    public int i = 0;
    // Use this for initialization

    // on collision number 3 you want it to end game
    //but on other collisions you want it to put you back at the begining
    //of the map
    // was thinking using the 
    //i = 3, if portal collisision is more than 3 end game
    void OnTriggerExit(Collider other)
    {
        

        if (i == 0)
        {
            player = other.gameObject;

            Reset2();

           
        }           
        else if (i == 1)
        {
            //OnCollisionEnter();
            Reset3();
        }
                                 
        else
        {
            SceneManager.LoadScene("Winner 1");
        }
    }

    // Use this for initialization
    void Reset()
    {
        player.transform.position =
            checkPoint.transform.position;
        player.GetComponent<Rigidbody>().velocity = Vector3.zero;
        player.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
        BallPos.transform.rotation = checkPoint.transform.rotation;
        ++i;

    }
    void Reset2()
    {
        ++i;
        player.transform.position =
        Check2.transform.position;
        player.GetComponent<Rigidbody>().velocity = Vector3.zero;
        player.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
        BallPos.transform.rotation = Check2.transform.rotation;

        Laptimer.transform.position =
        Check2.transform.position;
        Laptimer.GetComponent<Rigidbody>().velocity = Vector3.zero;
        Laptimer.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;

       
    }
    void Reset3()
    {
        ++i;
        player.transform.position =
        Check3.transform.position;
        player.GetComponent<Rigidbody>().velocity = Vector3.zero;
        player.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
        BallPos.transform.rotation = Check3.transform.rotation;

        Laptimer.transform.position =
        Check3.transform.position;
        Laptimer.GetComponent<Rigidbody>().velocity = Vector3.zero;
        Laptimer.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;

       
    }

}
