using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class lvl1struc : MonoBehaviour {

    public void OnMouseDown()
    {
        SceneManager.LoadScene("instruction lvl 1");
    }
}
