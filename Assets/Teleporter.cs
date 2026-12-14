using UnityEngine;

public class ConditionalTeleport : MonoBehaviour

{

    public Transform destination; // Target location

    public int requiredPoints = 7; // Points needed for teleportation

    private bool isTeleported = false;

    public int currentPoints; // Simulated points (replace with your actual points system)

    [SerializeField] GameObject player;


    private void OnTriggerEnter(Collider other)

    {

        if (other.CompareTag("Player"))

        {

            Debug.Log("Player detected");

            Teleport(other);

        }

    }

    private void Teleport(Collider other)

    {

        player = other.gameObject; // Find player by tag

        if (player != null)

        {

            player.GetComponent<CharacterController>().enabled = false;

            player.transform.position = new Vector3(destination.position.x, destination.position.y, destination.position.z + 5f);

            isTeleported = true; // Prevent repeated teleportation

            player.GetComponent<CharacterController>().enabled = true;

        }

    }

}

