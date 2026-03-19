using System;
using UnityEngine;
using UnityEngine.Events;

public class PlayerEvent : MonoBehaviour
{
    public UnityEvent onPlayer;
    private void OnTriggerEnter(Collider other)
    {

        if (other.tag == "Player")
        {
            onPlayer.Invoke();
        }
    }
}
