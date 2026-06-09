using UnityEngine;

public class CharacterSelectManager : MonoBehaviour
{
    public const string SelectedCharacterKey = "SelectedCharacter";

    public static CharacterSelectManager Instance;

    public CharacterData selectedCharacter;
    public string SelectedCharacterId => selectedCharacter ? selectedCharacter.id : PlayerPrefs.GetString(SelectedCharacterKey, string.Empty);

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SelectCharacter(CharacterData character)
    {
        if (!character)
            return;

        selectedCharacter = character;
        PlayerPrefs.SetString(SelectedCharacterKey, character.id);
        PlayerPrefs.Save();
        Debug.Log("Selected: " + character.characterName);
    }

    public CharacterData FindSavedCharacter(CharacterData[] characters)
    {
        if (selectedCharacter)
            return selectedCharacter;

        string savedId = PlayerPrefs.GetString(SelectedCharacterKey, string.Empty);
        if (string.IsNullOrEmpty(savedId) || characters == null)
            return null;

        foreach (CharacterData character in characters)
        {
            if (character && character.id == savedId)
                return character;
        }

        return null;
    }
}
