using UnityEngine;

public class Button : MonoBehaviour, IInteractable
{
    [SerializeField] private Door door;
    public void Start()
    {
        door = transform.parent.Find("Door").GetComponent<Door>();
    }
    public void Interact()
    {
        door.state = DoorState.Opening;
        Debug.Log("OPEN THE DOOR");
    }
}
