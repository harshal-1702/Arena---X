using UnityEngine;
using UnityEngine.EventSystems;

public class UIHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Vector3 scale = new Vector3(1.2f, 1.2f, 1.2f);

    Vector3 original;

    void Start()
    {
        original = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = scale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = original;
    }
}
