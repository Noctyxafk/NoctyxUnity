using UnityEngine;
using UnityEngine.InputSystem;
using Photon.Pun;

public class PlayerController1 : MonoBehaviourPunCallbacks
{
    [SerializeField] private float rotateSpeed;
    [SerializeField] private CameraFolow myCamScript;
    private PlayerMovement inputActions;
    private CharacterController controller;
    private Animator animator;
    private Vector2 movementInput;
    private Vector3 currentMovement;
    private  Quaternion rotateDir;
    private bool isRun;
    private bool isWalk;
    private PhotonView pv;

    private void Awake()
    {
        pv = GetComponentInParent<PhotonView>();
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        inputActions = new PlayerMovement();
        // Dacă începem să apăsăm tastele ("started") - să executăm metoda OnMovemntActions
        inputActions.CharacterController.Movement.started += OnMovemntActions;
        // Dacă valoarea se modifică (relevant pentru gamepada)
        inputActions.CharacterController.Movement.performed += OnMovemntActions;
        // Dacă am înceta să mai apăsăm tastele
        inputActions.CharacterController.Movement.canceled += OnMovemntActions; 

        inputActions.CharacterController.Run.started += OnRun;
        inputActions.CharacterController.Run.canceled += OnRun;
        
        inputActions.CharacterController.Movement.started += OnCameraMovement; 
        inputActions.CharacterController.Movement.performed += OnCameraMovement;
        inputActions.CharacterController.Movement.canceled += OnCameraMovement; 

        if(!pv.IsMine)
        {
            Destroy(myCamScript.gameObject);
        }

    }

    private void Update()
    {
        if(!pv.IsMine)
            return;
        AnimateControl();
        PlayerRotate();
    }

    private void FixedUpdate()
    {
        if(!pv.IsMine)
            return ;
        controller.Move(currentMovement * Time.fixedDeltaTime);
    }


    private void OnMovemntActions(InputAction.CallbackContext context)
    {
        // când metoda este declanșată - scrie datele despre tastele apăsate în movementInput
        movementInput = context.ReadValue<Vector2>();
        //din moment ce apăsările de butoane sunt citite în Vector 2, iar noi avem un joc 3D, să întoarcem axa Y, (săgețile sus și jos) la axa Z (mișcare înainte/înapoi)
        currentMovement.x = movementInput.x;
        currentMovement.z = movementInput.y;
        // dacă este apăsată cel puțin o tastă - scrie isWalk true.
        isWalk = movementInput.x != 0 || movementInput.y != 0;
    }

    private void OnRun(InputAction.CallbackContext context)
    {
        isRun = context.ReadValueAsButton();
    }

    private void OnEnable()
    {
        inputActions.CharacterController.Enable();
    }
    private void OnDisable()
    {
        inputActions.CharacterController.Disable();
    }
    private void PlayerRotate()
    {
        if(isWalk)
        {
            rotateDir = Quaternion.Lerp(transform.rotation, 
            Quaternion.LookRotation(currentMovement),Time.deltaTime * rotateSpeed);
            transform.rotation = rotateDir;
        }
    }
    private void AnimateControl()
    {
        animator.SetBool("isWalk", isWalk);
        animator.SetBool("isRun", isRun);

    }

    private void OnCameraMovement(InputAction.CallbackContext context)
    {
        myCamScript.SetOffset(currentMovement);
    }

    public void Respawn()
    {
        controller.enabled = false;
        transform.position = Vector3.up;
        controller.enabled = true;
    }
    
}
