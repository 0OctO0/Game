using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    [SerializeField] protected float damage = 10f;
    [SerializeField] protected float cooldown = 0.5f;

    protected bool canAttack = true;
    public bool CanAttack => canAttack;

    public abstract void Attack(Vector3 direction);
}