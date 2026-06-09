using UnityEngine;
using UnityEngine.UI;

public class CharacterCardUI : MonoBehaviour
{
    public CharacterData data;
    public Image icon;
    public Image border;
    public Color fallbackSelectedColor = Color.white;

    void Start()
    {
        if (icon && data)
            icon.sprite = data.icon;

        if (LobbyManager.Instance)
            RefreshVisual(LobbyManager.Instance.CurrentCharacter, LobbyManager.Instance.unselectedBorderColor);
    }

    public void Select()
    {
        if (LobbyManager.Instance)
            LobbyManager.Instance.SelectCharacter(data);
    }

    public void RefreshVisual(CharacterData selectedCharacter, Color unselectedColor)
    {
        if (icon && data)
            icon.sprite = data.icon;

        if (!border)
            return;

        bool isSelected = selectedCharacter == data;
        border.color = isSelected
            ? (data ? data.themeColor : fallbackSelectedColor)
            : unselectedColor;
        transform.localScale = isSelected ? Vector3.one * 1.05f : Vector3.one;
    }
}
