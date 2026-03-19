using UnityEngine;
using System.Collections;

public class DieScript : MonoBehaviour
{
    private void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Player"))
        {
            Player.Owner.Eliminate();
            StartCoroutine(WaitAndRespawn());
        }
    }

    IEnumerator WaitAndRespawn()
    {
        yield return new WaitForSeconds(2f);
        SaveLvlJimmy.RespawnPlayer();
    }
}