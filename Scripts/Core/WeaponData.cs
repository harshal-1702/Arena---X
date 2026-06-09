using UnityEngine;

[CreateAssetMenu(menuName = "Game/Weapon")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public Sprite icon;

    [Range(0, 100)] public int damage;
    [Range(0, 100)] public float fireRate;
    [Range(0, 100)] public float reloadSpeed;
    [Range(0, 100)] public float accuracy;
}
