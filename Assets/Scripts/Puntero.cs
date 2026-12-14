using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Puntero : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;
    private InputAction clickAction;

    void Awake()
    {
        clickAction = inputActions.FindActionMap("UI").FindAction("Submit");
    }

    void OnEnable() => clickAction.Enable();
    void OnDisable() => clickAction.Disable();

    void Update()
    {
        if (clickAction.WasPressedThisFrame())
        {
            Vector2 screenPos = Mouse.current.position.ReadValue();

            PointerEventData eventData = new PointerEventData(EventSystem.current)
            {
                position = screenPos
            };

            var results = new System.Collections.Generic.List<RaycastResult>();

            EventSystem.current.RaycastAll(eventData, results);

            foreach (var result in results)
            {
                Button btn = result.gameObject.GetComponentInParent<Button>();

                if (btn != null && btn.interactable)
                {
                    btn.onClick.Invoke();
                    break;
                }
            }
        }
    }
}
