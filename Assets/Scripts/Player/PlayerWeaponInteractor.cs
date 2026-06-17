using UnityEngine;

public class PlayerWeaponInteractor : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private float interactDistance = 3f;

    [SerializeField] private PlayerLoadout loadout;

    private WeaponPickup currentTarget;

    void Update()
    {
        CheckLook();

        if (Input.GetKeyDown(KeyCode.F))
        {
            TryPickup();
        }
    }

    void CheckLook()
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            WeaponPickup pickup = hit.collider.GetComponent<WeaponPickup>();

            if (pickup != null)
            {
                currentTarget = pickup;
                return;
            }
        }

        currentTarget = null;
    }

    void TryPickup()
    {
        if (currentTarget == null)
            return;

        loadout.EquipWeapon(currentTarget.weaponType, currentTarget.weaponData);

        Destroy(currentTarget.gameObject);

        currentTarget = null;
    }
}