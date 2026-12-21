using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.PlayerLoop;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField]
    private float interactionRange = 5.0f;
    public LayerMask interactionLayer;
    public Camera cam;
    [SerializeField]
    private TMP_Text interactText;

    [Header("Input Actions")]
    public InputActionReference interactAction;

    private void OnEnable()
    {
        interactAction.action.Enable();
    }

    private void Update()
    {
        var ray = Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, interactionRange, interactionLayer);
        if (ray)
        {
            Debug.Log("Hit: " + hit.collider.name + " at distance: " + hit.distance);
            Debug.DrawRay(transform.position, transform.forward * hit.distance, Color.red);

            if (hit.collider.gameObject.TryGetComponent(out IInteractable interactable))
            {
                interactText.text = interactable.interactionText;
                if (interactAction.action.IsPressed())
                    interactable.Interact();
                
            }
        }
        else {
            Debug.DrawRay(transform.position, transform.forward * hit.distance, Color.green);
            interactText.text = "";
        }
    }

}