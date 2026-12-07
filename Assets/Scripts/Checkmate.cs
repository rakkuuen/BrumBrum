using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkmate : MonoBehaviour
{
    public GameObject player;

    public GameObject checkPoint;

    public GameObject BallPos;


    // Use this for initialization

    void OnTriggerExit(Collider other)
    {
        player = other.gameObject;

        Reset();
    }
    // Use this for initialization
    void Reset()
    {
        player.transform.position =
            checkPoint.transform.position;
        player.GetComponent<Rigidbody>().velocity = Vector3.zero;
        player.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
        BallPos.transform.rotation = checkPoint.transform.rotation;

    }
}
