using UnityEngine;
using UnityEngine.UI;

public class CharacterManager : MonoBehaviour
{
    public CharacterData[] characters;

    public Transform spawnPoint;

    public Text characterNameText;
    public Image portraitImage;

    int currentIndex;

    GameObject currentCharacter;

    void Start()
    {
        if (characters == null || characters.Length == 0)
            return;

        SpawnCharacter(0);
    }

    public void NextCharacter()
    {
        currentIndex++;

        if (currentIndex >= characters.Length)
            currentIndex = 0;

        SpawnCharacter(currentIndex);
    }

    public void PreviousCharacter()
    {
        currentIndex--;

        if (currentIndex < 0)
            currentIndex = characters.Length - 1;

        SpawnCharacter(currentIndex);
    }

    void SpawnCharacter(int index)
    {
        if (characters == null || characters.Length == 0 || index < 0 || index >= characters.Length)
            return;

        if (currentCharacter != null)
            Destroy(currentCharacter);

        CharacterData data = characters[index];

        currentCharacter = Instantiate(
            data.prefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        if (characterNameText)
            characterNameText.text = data.characterName;

        if (portraitImage)
            portraitImage.sprite = data.portrait ? data.portrait : data.icon;
    }
}
