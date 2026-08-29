using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
public enum DoorState
{
    Closed,
    Closing,
    Opened,
    Opening
}

public class Door : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private Vector3 target = new Vector3(0, 3f, 0);
    public DoorState state = DoorState.Closed;
    void Update()
    {
        switch(state)
        {
            case DoorState.Closed:
                break;
            case DoorState.Opening:
                StartCoroutine("OpenDoor");
                break;
            case DoorState.Opened:
             break;
        }
    }

    // public void OpenDoor()
    // {
    //     transform.localPosition = Vector3.MoveTowards(transform.localPosition, target, speed * Time.deltaTime);
    // }
    private IEnumerator OpenDoor()
    {
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, target, speed * Time.deltaTime);
        yield return new WaitForSeconds(2);
        state = DoorState.Opened;
    }
    
}
