using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Checkpoint Settings")]
    [Tooltip("Nom unique pour ce checkpoint")]
    public string checkpointID = "Checkpoint1";

    [Tooltip("Optionnel : couleur pour le joueur ou indicateur")]
    public Color activeColor = Color.green;

    private void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Player"))
        {
           
            PlayerPrefs.SetFloat(checkpointID + "_x", col.transform.position.x);
            PlayerPrefs.SetFloat(checkpointID + "_y", col.transform.position.y);
            PlayerPrefs.SetFloat(checkpointID + "_z", col.transform.position.z);
            
            PlayerPrefs.SetString("LastCheckpoint", checkpointID);
            PlayerPrefs.Save();

            Debug.Log("Checkpoint " + checkpointID + " activé !");
        }
    }
}