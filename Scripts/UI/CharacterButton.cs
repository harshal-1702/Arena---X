using UnityEngine;

public class CharacterButton : MonoBehaviour
{
    public CharacterData character;

    public void OnClick()
    {
        CharacterSelectManager.Instance.SelectCharacter(character);
    }
}
