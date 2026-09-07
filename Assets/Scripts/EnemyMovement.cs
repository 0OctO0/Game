using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float wanderStrength = 0.4f;
    [SerializeField] private float wanderChangeRate = 2f;

    private Rigidbody rb;
    private Transform target;
    private float noiseSeed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        noiseSeed = Random.value * 100f; // Randomize the noise seed for each enemy
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            target = player.transform;
        }
    }

    private void FixedUpdate()
    {
        if (target == null) return;

        Vector3 toPlayer = (target.position - transform.position).normalized;
        toPlayer.y = 0f; // Keep movement in the horizontal plane
        Vector3 baseDir = toPlayer.normalized;

        // Calculate wandering offset using Perlin noise
        float t = Time.time * wanderChangeRate;
        float offset = (Mathf.PerlinNoise(noiseSeed, t) - 0.5f) * 2f; // Range [-1, 1]

        // rotate baseDir around Y by the offset angle
        float angle = offset * wanderStrength * 90f; // scaled to degrees
        Vector3 wanderDir = Quaternion.Euler(0f, angle, 0f) * baseDir;

        rb.linearVelocity = new Vector3(wanderDir.x * speed, rb.linearVelocity.y, wanderDir.z * speed);
    }
}