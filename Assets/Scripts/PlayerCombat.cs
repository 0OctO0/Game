using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private WeaponBase equippedWeapon;
    private PlayerControls controls;

    private void Awake()
    {
        controls = new PlayerControls();
        controls.Gameplay.Attack.performed += ctx => TryAttack();
    }

    private void OnEnable() => controls.Enable();
    private void OnDisable() => controls.Disable();

    private void TryAttack()
    {
        if (equippedWeapon == null || !equippedWeapon.CanAttack) return;
        equippedWeapon.Attack(GetMouseDirection());
    }

    private Vector3 GetMouseDirection()
    {
       Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
       Plane ground = new Plane(Vector3.up, transform.position);

       if (ground.Raycast(ray, out float dist))
        {
            Vector3 dir = ray.GetPoint(dist) - transform.position;
            dir.y = 0f;
            return dir.normalized;
        }

        return transform.forward; // fallback direction
    }
}