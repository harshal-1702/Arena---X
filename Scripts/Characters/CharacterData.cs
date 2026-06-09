using UnityEngine;

[CreateAssetMenu(fileName = "Character", menuName = "ArenaX/Character")]
public class CharacterData : ScriptableObject
{
    public string id;
    public string characterName;
    public Sprite icon;
    public int health = 100;
    public int damage = 20;
    public float speed = 6f;
    public GameObject prefab;
    public Sprite portrait;

    [Range(0, 100)] public int defense = 50;
    [Range(0, 100)] public int attack = 50;

    public WeaponData weapon;
    public Color themeColor = Color.white;
}
