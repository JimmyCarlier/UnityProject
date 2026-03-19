using UnityEngine;

public class PortalTeleport : MonoBehaviour
{
    public Transform destination;
    public int requiredLevel = 1; 
    public float bumpForce = 60f; 

    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        Debug.Log(PlayerPrefs.GetInt("Level1Completed", 0));
        if (player != null)
        {
        
            bool levelCompleted = requiredLevel == 0 || PlayerPrefs.GetInt("Level" + requiredLevel + "Completed", 0) == 1;

            if (levelCompleted)
            {
             
                CharacterController controller = player.GetComponent<CharacterController>();
                controller.enabled = false;
                player.transform.position = destination.position;
                controller.enabled = true;
            }
            else
            {
                Vector3 pushDirection = new Vector3(-1, 0.5f, 0).normalized;
                player.AddForce(pushDirection * bumpForce);

                Debug.Log("Vous devez terminer le niveau précédent pour passer !");
            }
        }
    }
}