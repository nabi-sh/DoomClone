using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float momentum = 5f;
    public float playerSpeed = 10f;
    public float gravity = -10f;
    private CharacterController cc;
    private float inputX;
    private float inputZ;
    private Vector3 inputVector;
    private Vector3 moveVector;
    void Start()
    {
        cc = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        GetInput();
        MovePlayer();

    }

    void GetInput()
    {
        inputX = Input.GetAxisRaw("Vertical");
        inputZ = Input.GetAxisRaw("Horizontal");

        if (Input.GetKey(KeyCode.A) ||
            Input.GetKey(KeyCode.W) ||
            Input.GetKey(KeyCode.S) ||
            Input.GetKey(KeyCode.D))
        {
            inputVector = transform.forward * inputX + transform.right * inputZ;
            inputVector.Normalize();
        } else
        {
            inputVector = Vector3.Lerp(inputVector, Vector3.zero, momentum * Time.deltaTime);
        }

        moveVector = (inputVector * playerSpeed) + (Vector3.up * gravity);


    }

    void MovePlayer()
    {
        cc.Move(moveVector * Time.deltaTime);
    }
}
