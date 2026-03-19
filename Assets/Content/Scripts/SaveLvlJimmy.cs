using UnityEngine;

public class SaveLvlJimmy : MonoBehaviour
{
    private static Vector3 checkpointPosition;
    private static bool hasCheckpoint = true;

    private void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Player"))
        {
            checkpointPosition = col.transform.position;
            hasCheckpoint = true;
            Debug.Log("Checkpoint sauvegardé : " + checkpointPosition);
        }
    }


    public static void RespawnPlayer()
    {
        if (hasCheckpoint)
        {
            Player.Instance.Teleport(checkpointPosition);
            Player.Instance.SetState(Player.PlayerState.Idle);

            Debug.Log("Joueur respawné au checkpoint");
        }
    }
}