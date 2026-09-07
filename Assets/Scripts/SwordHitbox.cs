using UnityEngine;

public class SwordHitbox : MonoBehaviour
{
    [SerializeField] private Sword sword;

    private void OnTriggerEnter(Collider other)
    {
        sword.RegisterHit(other);
    }
}