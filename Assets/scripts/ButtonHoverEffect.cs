using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale; // Store the initial scale of the button
    }

    // On hover - scale the button up
    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = originalScale * 1.1f; // Slightly scale the button when hovered
    }

    // On exit - return to original scale
    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = originalScale; // Reset to original size when the pointer exits
    }
}
