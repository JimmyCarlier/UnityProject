using UnityEngine;

public class LevelTrigger : MonoBehaviour
{
    public int levelNumber = 1; 

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (levelNumber == 1 || PlayerPrefs.GetInt("Level" + (levelNumber - 1) + "Completed", 0) == 1)
            {
                PlayerPrefs.SetInt("Level" + levelNumber + "Completed", 1);
                PlayerPrefs.Save();
                Debug.Log("Niveau " + levelNumber + " terminé !");
            }
            else
            {
                Debug.Log("Vous devez terminer le niveau précédent !");
            }
        }
    }
}