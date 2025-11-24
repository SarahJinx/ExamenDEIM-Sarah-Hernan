using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 5f;
    private float sprintSpeed;
    public float gravity = -9.81f;

    public float mouseSens = 2f;
    public Transform playerCamera;

    private CharacterController controller;
    private Vector3 velocity;

    private Vector3 move;
    private float x;
    private float y;
    private float z;
    private bool isRunning;
    private float currentSpeed;
    
    //private float xRotation = 0f;
    //private float mouseX;
    //private float mouseY;

    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;

        if (playerCamera == null)
        {
            playerCamera = Camera.main?.transform;
            if (playerCamera == null)
            {
                Debug.LogError("no camera assigned");
            }
        }

        sprintSpeed = walkSpeed * 1.67f;
    }

    // Update is called once per frame
    void Update()
    {
        //HandleMouseLook();
        HandleMovement();
        HandleGravity();

        controller.Move(move * Time.deltaTime);

        //if (Input.GetKey(KeyCode.LeftAlt))
        //{
        //    ToggleCursorLock();
        //}
    }

    void HandleMovement()
    {
        x = Input.GetAxis("Horizontal");
        z = Input.GetAxis("Vertical");

        isRunning = Input.GetKey(KeyCode.LeftShift);
        currentSpeed = isRunning ? sprintSpeed : walkSpeed;

        move = transform.right * x + transform.forward * z;
        move = Vector3.ClampMagnitude(move, 1f) * currentSpeed;
        move.y = velocity.y;
    }

    void HandleGravity()
    {
        velocity.y += gravity * Time.deltaTime;
    }
}
