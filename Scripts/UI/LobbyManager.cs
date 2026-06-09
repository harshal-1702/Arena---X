using UnityEngine;
using UnityEngine.UI;

public class LobbyManager : MonoBehaviour
{
    public static LobbyManager Instance;

    [Header("Characters")]
    public CharacterData[] characters;
    CharacterData current;

    [Header("UI")]
    public Image characterIcon;
    public Text characterName;

    public Slider defenseBar;
    public Slider healthBar;
    public Slider attackBar;
    public Slider speedBar;

    [Header("Weapon UI")]
    public Image weaponIcon;
    public Text weaponName;
    public Slider damageBar;
    public Slider fireRateBar;
    public Slider reloadBar;
    public Slider accuracyBar;

    [Header("Theme")]
    public Image glowPanel;

    [Header("Card Colors")]
    public Color unselectedBorderColor = new Color(1f, 1f, 1f, 0.2f);

    CharacterCardUI[] cards;

    public CharacterData CurrentCharacter => current;

    void Awake()
    {
        Instance = this;
        cards = GetComponentsInChildren<CharacterCardUI>(true);
    }

    void Start()
    {
        CharacterData selected = null;

        if (CharacterSelectManager.Instance)
            selected = CharacterSelectManager.Instance.FindSavedCharacter(characters);

        if (!selected && characters != null && characters.Length > 0)
            selected = characters[0];

        if (selected)
            SelectCharacter(selected);
    }

    public void SelectCharacter(CharacterData character)
    {
        if (!character)
            return;

        current = character;

        if (characterIcon)
            characterIcon.sprite = character.icon;
        if (characterName)
            characterName.text = character.characterName;

        if (defenseBar)
            defenseBar.value = character.defense / 100f;
        if (healthBar)
            healthBar.value = character.health / 100f;
        if (attackBar)
            attackBar.value = character.attack / 100f;
        if (speedBar)
            speedBar.value = character.speed / 100f;

        if (character.weapon)
        {
            if (weaponIcon)
                weaponIcon.sprite = character.weapon.icon;
            if (weaponName)
                weaponName.text = character.weapon.weaponName;

            if (damageBar)
                damageBar.value = character.weapon.damage / 100f;
            if (fireRateBar)
                fireRateBar.value = character.weapon.fireRate / 100f;
            if (reloadBar)
                reloadBar.value = character.weapon.reloadSpeed / 100f;
            if (accuracyBar)
                accuracyBar.value = character.weapon.accuracy / 100f;
        }
        else
        {
            if (weaponIcon)
                weaponIcon.sprite = null;
            if (weaponName)
                weaponName.text = "None";
            if (damageBar)
                damageBar.value = 0f;
            if (fireRateBar)
                fireRateBar.value = 0f;
            if (reloadBar)
                reloadBar.value = 0f;
            if (accuracyBar)
                accuracyBar.value = 0f;
        }

        if (glowPanel)
            glowPanel.color = character.themeColor;

        if (CharacterSelectManager.Instance)
            CharacterSelectManager.Instance.SelectCharacter(character);
        else
        {
            PlayerPrefs.SetString(CharacterSelectManager.SelectedCharacterKey, character.id);
            PlayerPrefs.Save();
        }

        if (CharacterDisplay.Instance)
            CharacterDisplay.Instance.Show(character.prefab);

        RefreshCards();
    }

    void RefreshCards()
    {
        if (cards == null || cards.Length == 0)
            cards = GetComponentsInChildren<CharacterCardUI>(true);

        foreach (CharacterCardUI card in cards)
        {
            if (card)
                card.RefreshVisual(current, unselectedBorderColor);
        }
    }
}
