using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;

public class Desu : MonoBehaviour
{

    public float timeRemaining = 10.0f;

    private GUIText GUItext;

    public PlayMakerFSM FSM;

    void Start()
    {
        GUItext = GetComponent<GUIText>();

        //FSM = GetComponent<PlayMakerFSM>();
        FSM.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (timeRemaining >= 1.0)
        {
            timeRemaining -= Time.deltaTime;
            GUItext.text = timeRemaining.ToString("0");


        }
        else
        {
            GUItext.text = "!GO!";
            Debug.Log("!GO!");

            //Enable Control
            FSM.enabled = true;
        }
    }
}

