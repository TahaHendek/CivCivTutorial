using UnityEngine;

public class PlayerController : MonoBehaviour
{
    
    private Rigidbody playerRigidBody;

    private float horizontalInput, verticalInput;

    private Vector3 movementDirection;

    [Header("References")]
    [SerializeField] private Transform orientationTransform;

    [Header("Movement Settings")]
    [SerializeField] private float movementSpeed;
    [SerializeField] private KeyCode movementKey;

    [Header("Jump Settings")]
    [SerializeField] private KeyCode jumpKey;
    [SerializeField] private float jumpForce;
    [SerializeField] private bool canJump;
    [SerializeField] private float jumpCooldown;

    [Header("Ground Check Settings")]
    [SerializeField] private float playerHeight;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundDrag;

    [Header("Sliding Settings")]
    [SerializeField] private KeyCode slideKey;
    [SerializeField] private float slideMultiplier;
    [SerializeField] private float slideDrag;

    
    private bool isSliding;


    private void Awake() {
        playerRigidBody = GetComponent<Rigidbody>();
        playerRigidBody.freezeRotation = true;
    }

    private void Update()
    {
        SetInput();
        SetPlayerDrag();
        LimitPlayerSpeed();
    }

    private void FixedUpdate()
    {
        SetPlayerMovement();
    }

    private void SetInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        if (Input.GetKeyDown(slideKey))
        {
            isSliding = true;
            Debug.Log("Sliding");
        }
        else if (Input.GetKeyDown(movementKey))
        {
            isSliding = false;
            Debug.Log("Moving");
        }
        else if (Input.GetKey(jumpKey) && canJump && OnGround())
        {
            //Zıplama İşlemi Gerçekleşecek
            canJump = false;
            SetPlayerJump();
            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void SetPlayerMovement()
    {
        movementDirection = orientationTransform.forward * verticalInput + orientationTransform.right * horizontalInput;
        
        if (isSliding)
        {
            playerRigidBody.AddForce(movementDirection.normalized * movementSpeed * slideMultiplier, ForceMode.Force);
        }
        else
        {
            playerRigidBody.AddForce(movementDirection.normalized * movementSpeed, ForceMode.Force);
        }
    }

    private void SetPlayerJump()
    {
        playerRigidBody.linearVelocity = new Vector3(playerRigidBody.linearVelocity.x, 0f, playerRigidBody.linearVelocity.z);
        playerRigidBody.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }

    private void LimitPlayerSpeed()
    {
        Vector3 flatVelocity = new Vector3(playerRigidBody.linearVelocity.x, 0f, playerRigidBody.linearVelocity.z);

        if (flatVelocity.magnitude > movementSpeed)
        {
            Vector3 limittedVelocity = flatVelocity.normalized * movementSpeed;
            playerRigidBody.linearVelocity = new Vector3(limittedVelocity.x, playerRigidBody.linearVelocity.y, limittedVelocity.z);
        }
    }
    
    private void ResetJump()
    {
        canJump = true;
    }

    private bool OnGround()
    {
        return Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, groundLayer);
    }

    private void SetPlayerDrag()
    {
        if (isSliding)
        {
            playerRigidBody.linearDamping = slideDrag;
        }
        else
        {
            playerRigidBody.linearDamping = groundDrag;
        }
    }

}
