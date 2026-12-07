using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Levelthri : MonoBehaviour {

    public void OnMouseDown()
    {
        SceneManager.LoadScene("broom lvl3");
    }
}
