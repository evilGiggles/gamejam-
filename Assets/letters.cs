using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class letters : MonoBehaviour
{
    public GameObject letterUI;
    bool toggle;

    public void openCloseletter()
    {
        toggle = !toggle;
        if (toggle == false) ;
        {
            letterUI.SetActive(false);
        }
        if (toggle == true)
        {
            letterUI.SetActive(true);
        }
    }
}
        
    
    


