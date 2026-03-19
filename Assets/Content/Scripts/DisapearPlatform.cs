using UnityEngine;
using System.Collections;

public class DisappearPlatform : MonoBehaviour
{
    public float respawnTime = 1.5f;

    private MeshRenderer mesh;
    private Collider col;

    void Start()
    {
        mesh = GetComponent<MeshRenderer>();
        col = GetComponent<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            mesh.enabled = false;
            col.enabled = false;

            StartCoroutine(Respawn());
        }
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnTime);
        mesh.enabled = true;
        col.enabled = true;
    }
}