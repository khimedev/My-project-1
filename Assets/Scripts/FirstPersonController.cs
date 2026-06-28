using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("Movement")] 
    [SerializeField] private float movementSpeed;

    private CharacterController controller;
    private Camera cam;
    

    private Vector2 inputVector;
    private PlayerInput playerInput;
    private Animator animator;
    
    public PlayerInput PlayerInput { get; private set; }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        this.playerInput = this.gameObject.GetComponent<PlayerInput>();
        cam = Camera.main;
        animator = this.GetComponent<Animator>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Se ejecuta por cada vez que se activa este gameObject.
    private void OnEnable()
    {
        // En cuanto pulso el espacio, se lanza el evento "started"
        // me suscribo al evento a partir de un delegado
        playerInput.actions["Move"].performed += UpdateMovement;
        playerInput.actions["Move"].canceled += UpdateMovement;
    }

    // Se ejecuta por cada vez que se desactiva
    private void OnDisable()
    {
        playerInput.actions["Move"].performed -= UpdateMovement;
        playerInput.actions["Move"].canceled -= UpdateMovement;

    }

    private void UpdateMovement(InputAction.CallbackContext ctx)
    {
        //inputVector.x corresponde con la horizontal del teclado
        //inputVector.y corresponde con la vertical del teclado
        inputVector = ctx.ReadValue<Vector2>();
    }
    
 

    void Update()
    {
        MoveAndRotate();
    }

    private void MoveAndRotate()
    {
        // Rotar el cuerpo con la cámara
        transform.rotation = Quaternion.Euler(0, cam.transform.eulerAngles.y, 0);
        
        // Calcular movimiento
        Vector3 movement = Vector3.zero;
        
        if (inputVector.magnitude > 0)
        {
            // Calcular ángulo basado en input y cámara
            float angle = Mathf.Atan2(inputVector.x, inputVector.y) * Mathf.Rad2Deg + cam.transform.eulerAngles.y;
            
            // Calcular velocidad (respeta magnitud del joystick)
            float speed = movementSpeed * inputVector.magnitude;
            
            // Pasar la velocidad al animator
            animator.SetFloat("Speed", speed, 0.1f, Time.deltaTime);            
            
            // Rotar Vector3.forward al ángulo calculado
            Vector3 direction = Quaternion.Euler(0, angle, 0) * Vector3.forward;
            
            movement = direction * speed;
        }
        else
        {
            animator.SetFloat("Speed", 0, 0.1f, Time.deltaTime);
        }
        
        // Aplicar movimiento
        controller.Move((movement) * Time.deltaTime);
    }
    
}
