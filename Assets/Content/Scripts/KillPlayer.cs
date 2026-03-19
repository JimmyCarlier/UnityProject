using UnityEngine;

public class KillOnTouch : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (Player.Instance && Player.Instance.gameObject == other.gameObject)
        {
      
            string lastCheckpoint = PlayerPrefs.GetString("LastCheckpoint", "");

            Vector3 respawnPos;

            if (!string.IsNullOrEmpty(lastCheckpoint))
            {
                float x = PlayerPrefs.GetFloat(lastCheckpoint + "_x", other.transform.position.x);
                float y = PlayerPrefs.GetFloat(lastCheckpoint + "_y", other.transform.position.y);
                float z = PlayerPrefs.GetFloat(lastCheckpoint + "_z", other.transform.position.z);

                respawnPos = new Vector3(x, y, z);
            }
            else
            {
           
                respawnPos = other.transform.position;
                Debug.LogWarning("Aucun checkpoint trouvé ! Le joueur reste à sa position actuelle.");
            }

    
            Player.Instance.Teleport(respawnPos);
        }
    }
}