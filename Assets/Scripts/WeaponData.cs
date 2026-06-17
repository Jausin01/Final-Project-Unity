using UnityEngine;

[System.Serializable]
public class WeaponData
{
    public string weaponName;

    public float damage;
    public float accuracyBonus;

    public GameObject meshPrefab;
    public GameObject hitVFXPrefab;
}
