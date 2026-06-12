using UnityEngine;

public class TopDownCarController3D : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 10f;
    public float turnSpeed = 120f;

    private Rigidbody carBody;

    private float moveInput;
    private float turnInput;

    void Awake()
    {
        carBody = GetComponent<Rigidbody>();
    }

    void Update()
    {
        moveInput = Input.GetAxis("Vertical");     // W/S
        turnInput = Input.GetAxis("Horizontal");   // A/D
    }

    void FixedUpdate()
    {
        MoveCar();
        TurnCar();
    }

    void MoveCar()
    {
        Vector3 moveDirection = transform.forward * moveInput * moveSpeed;

        carBody.linearVelocity = new Vector3(
            moveDirection.x,
            carBody.linearVelocity.y,
            moveDirection.z
        );
    }

    void TurnCar()
{
    float turnAmount = turnInput * turnSpeed * Time.fixedDeltaTime;

    Quaternion turnRotation = Quaternion.Euler(0f, turnAmount, 0f);

    carBody.MoveRotation(carBody.rotation * turnRotation);
}
}