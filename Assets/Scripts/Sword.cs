using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Sword : WeaponBase
{
    [SerializeField] private float swingArc = 100f;
    [SerializeField] private float swingDuration = 0.15f;
    [SerializeField] private Collider hitboxCollider;
    [SerializeField] private float angleOffset = 0f;

    private HashSet<Collider> hitThisSwing = new HashSet<Collider>();

    private void Awake()
    {
        hitboxCollider.enabled = false;
    }

    public override void Attack(Vector3 direction)
    {
        if (!canAttack) return;

        StartCoroutine(SwingRoutine(direction));   
    }

    private IEnumerator SwingRoutine(Vector3 direction)
    {
        canAttack = false;
        hitThisSwing.Clear();

        float baseAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + angleOffset;
        float startAngle = baseAngle - swingArc / 2f;
        float endAngle = baseAngle + swingArc / 2f;

        transform.localRotation = Quaternion.Euler(0f, startAngle, 0f);
        hitboxCollider.enabled = true;

        float elapsed = 0f;
        while (elapsed < swingDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / swingDuration;
            transform.localRotation = Quaternion.Euler(0f, Mathf.Lerp(startAngle, endAngle, t), 0f);
            yield return null;
        }

        hitboxCollider.enabled = false;
        yield return new WaitForSeconds(Mathf.Max(0f, cooldown - swingDuration));
        canAttack = true;
    }

   public void RegisterHit(Collider other)
    {
        if (!hitThisSwing.Add(other)) return; // Already hit this collider in this swing

        other.GetComponent<IDamageable>()?.TakeDamage(damage);
    }
}