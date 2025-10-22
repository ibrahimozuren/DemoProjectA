using UnityEngine;
using UnityEngine.EventSystems;

public class DynamicJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    public RectTransform joystickBG;
    public RectTransform joystickHandle;
    public float handleLimit = 140f;

    [HideInInspector]
    public Vector2 inputDirection;

    private Vector2 joystickCenter;

    void Start()
    {
        joystickBG.gameObject.SetActive(false);
    }

    public void OnPointerDown(PointerEventData eventData) // týklayýnca gelen joystick
    {
        Debug.Log("PointerDown"); 
        joystickBG.gameObject.SetActive(true);
        joystickBG.position = eventData.position;
        joystickHandle.position = eventData.position;
        joystickCenter = eventData.position;
    }

    public void OnDrag(PointerEventData eventData) // belli bir çekme sonrasý hareket
    {
        Vector2 direction = eventData.position - joystickCenter;
        float radius = handleLimit;
        direction = Vector2.ClampMagnitude(direction, radius);
        joystickHandle.position = joystickCenter + direction;
        inputDirection = direction / radius;
    }

    public void OnPointerUp(PointerEventData eventData) // basmayý býrakýnca kaybolma
    {
        Debug.Log("PointerUp");
        joystickBG.gameObject.SetActive(false);
        inputDirection = Vector2.zero;
    }
}
