using UnityEngine;

public class EnemyContactDamage: MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private float damageInterval = 1f;

    private float lastDamageTime = -999f;

    private void OnCollisionStay(Collision collision)
    {
        if (Time.time < lastDamageTime + damageInterval) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            var hp = collision.gameObject.GetComponent<Health>();
            if (hp != null)
            {
                hp.TakeDamage(damage);
                lastDamageTime = Time.time;
            }
        }
    }
}