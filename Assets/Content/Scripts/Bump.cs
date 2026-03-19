using UnityEngine;

public class Bump : MonoBehaviour
{
    public static Player Instance { get; private set; }
    [SerializeField] private float _force = 60;
    [SerializeField] private float _duration = .4f;
    [SerializeField] private AnimationCurve curve = AnimationCurve.EaseInOut(0,1,1,0);
    private void OnTriggerEnter(Collider col)
    {
        if (Player.Instance && col.gameObject == Player.Instance.gameObject)
        {
            Debug.Log(col.gameObject.name);
            Player.Instance.AddForce(Vector3.up * _force);
        }
    }
}