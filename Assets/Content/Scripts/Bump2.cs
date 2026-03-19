using UnityEngine;
using UnityEngine.Events;

public class Bump2 : MonoBehaviour
{
    [SerializeField] private float _force = 60f;
    [SerializeField] private float _duration = 0.4f;
    [SerializeField] private AnimationCurve curve = AnimationCurve.EaseInOut(0, 1, 1, 0);
    [SerializeField] private UnityEvent _onBump;
    
    private void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Player"))
        {
            Player player = col.GetComponent<Player>();

            if (player != null)
            {
                player.AddForce(Vector3.up * _force);
                _onBump?.Invoke();
            }
        }
    }
}