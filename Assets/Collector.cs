using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Collector : MonoBehaviour
{
private int safe = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "safe")
        {
            safe++;
            Debug.Log(safe);
            Destroy(other.gameObject);
        }
    }


}
