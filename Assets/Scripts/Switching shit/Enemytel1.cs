using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemytel1 : MonoBehaviour
{

    void OnCollisionEnter(Collision col)
    {

        if (col.gameObject.name == "Sphere")
        {
            SceneManager.LoadScene("Death 1");
        }
    }
}
//    public void OnCollisionEnter()
//    {
//        SceneManager.LoadScene("Death 1");
//    }
//}

//    public void OnCollisionEnter()
//    {
//        SceneManager.LoadScene("Death 1");
//        Debug.Log("Collided");
//    }
//}
