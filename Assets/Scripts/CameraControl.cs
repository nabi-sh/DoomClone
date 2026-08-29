using UnityEngine;

public class CameraControl : MonoBehaviour
{
    public float sensitivity = 5f;
    const string mouseX = "Mouse X";
    private float mousePos;
    private Ray lookingDirection;
    private float interactionDistance = 4f;
    [SerializeField] private LayerMask interactionLayer;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        mousePos += Input.GetAxis(mouseX) * sensitivity;
        transform.localRotation = Quaternion.Euler(0, mousePos, 0);
        CheckInteraction();
    }
    void CheckInteraction() // interact with an object
    {
        if (Input.GetKeyDown(KeyCode.E))
        {    
            lookingDirection  = new Ray(transform.position, transform.forward);
            if(Physics.Raycast(lookingDirection, out RaycastHit interactableHit, interactionDistance, interactionLayer))
            {
                interactableHit.collider.gameObject.TryGetComponent(out IInteractable interactable);
                if (interactable != null)
                {
                    interactable.Interact();
                }
            }
        }
    }
}