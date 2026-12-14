using UnityEngine;

public class PhoneTrigger : MonoBehaviour
{
    public GameObject[] Texts;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //randomly choose an index number for an array // Ideally between 0 to number of elements in the array
            //        Random.Range(number1, number2) store this into an int variable called index
            Texts[1].SetActive(true);
        }
    }
}
