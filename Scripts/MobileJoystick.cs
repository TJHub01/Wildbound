using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MobileJoystick : MonoBehaviour,
    IPointerDownHandler,
    IDragHandler,
    IPointerUpHandler
{
    public RectTransform background;
    public RectTransform handle;

    public float Horizontal { get; private set; }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (background == null || handle == null)
            return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 position))
        {
            Vector2 radius = background.rect.size * 0.5f;

            Vector2 input = new Vector2(
                position.x / radius.x,
                position.y / radius.y
            );

            input = Vector2.ClampMagnitude(input, 1f);

            Horizontal = input.x;

            handle.anchoredPosition = new Vector2(
                input.x * radius.x,
                input.y * radius.y
            );
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Horizontal = 0f;

        if (handle != null)
            handle.anchoredPosition = Vector2.zero;
    }
}