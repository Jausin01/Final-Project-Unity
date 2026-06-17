using UnityEngine;

public class PlayerLoadout : MonoBehaviour
{
    public WeaponData meleeWeapon;
    public WeaponData rangedWeapon;

    [SerializeField] private Transform meleeSocket;
    [SerializeField] private Transform rangedSocket;

    private GameObject currentMeleeMesh;
    private GameObject currentRangedMesh;

    void Start()
    {
        EquipWeapon(PlayerActionType.Melee, meleeWeapon);
        EquipWeapon(PlayerActionType.Ranged, rangedWeapon);
    }

    public WeaponData GetWeapon(PlayerActionType type)
    {
        return type == PlayerActionType.Melee ? meleeWeapon : rangedWeapon;
    }

    public void EquipWeapon(PlayerActionType type, WeaponData newWeapon)
    {
        if (type == PlayerActionType.Melee)
        {
            meleeWeapon = newWeapon;
            UpdateMesh(ref currentMeleeMesh, meleeSocket, newWeapon);
        }
        else if (type == PlayerActionType.Ranged)
        {
            rangedWeapon = newWeapon;
            UpdateMesh(ref currentRangedMesh, rangedSocket, newWeapon);
        }
    }

    void UpdateMesh(ref GameObject current, Transform socket, WeaponData data)
    {
        if (current != null)
            Destroy(current);

        if (data.meshPrefab != null)
        {
            current = Instantiate(data.meshPrefab, socket);
            current.transform.localPosition = Vector3.zero;
            current.transform.localRotation = Quaternion.identity;
        }
    }
}