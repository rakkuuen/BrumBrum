using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class nokrotkin : MonoBehaviour {

    public GameObject localCheckPoint;


    public GameObject world;

    void OnTriggerEnter()
    {
        world.GetComponent<Checkmate>().checkPoint = localCheckPoint;
    }
}
