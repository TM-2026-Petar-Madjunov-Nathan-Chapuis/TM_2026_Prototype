using TM.Player;
using UnityEngine;

public class Cave : MonoBehaviour
{
    public GameObject player;
    private PlayerController playerController;

    private void Start()
    {
        if (player != null)
        {
            playerController = player.GetComponent<PlayerController>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player && playerController != null)
        {
            playerController.isInCave = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == player && playerController != null)
        {
            playerController.isInCave = false;
        }
    }
}