using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class interaction : MonoBehaviour
{
    public float interactionDistance;
    public GameObject interactionText;
    public LayerMask interactionLayers;

    void FixedUpdate()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.forward, out hit, interactionDistance, interactionLayers)) ;
        {
            if (!hit.collider.gameObject.GetComponent<letters>())
            {
                interactionText.SetActive(true);
                if (Input.GetKeyDown(KeyCode.E))
                {
                    hit.collider.gameObject.GetComponent<letters>().openCloseletter();
                }
            }
            else
            {
                interactionText.SetActive(false);

            }
            
        }
    }
}
        

