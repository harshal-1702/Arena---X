using UnityEngine;
using UnityEngine.UI;

public class CharacterUI : MonoBehaviour
{
    public Text nameText;

    void Update()
    {
        if (!nameText)
            return;

        CharacterData selectedCharacter = null;

        if (LobbyManager.Instance)
            selectedCharacter = LobbyManager.Instance.CurrentCharacter;
        else if (CharacterSelectManager.Instance)
            selectedCharacter = CharacterSelectManager.Instance.selectedCharacter;

        nameText.text = selectedCharacter ? selectedCharacter.characterName : string.Empty;
    }
}
