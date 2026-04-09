using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    

    [Header("jump")]

    [SerializeField] float jumpForce = 0f;
    [SerializeField] float sphere;
    [SerializeField] GameObject groundPoint;

    [Header("movement")]

    [SerializeField] float sprintCrouch = 2f;
    [SerializeField] float playerSpeed = 5f;

    [Header("else")]

    [SerializeField] LayerMask layer;
    Rigidbody playerRigitbody;
    Vector2 input;


    private void Start()
    {
        playerRigitbody = GetComponent<Rigidbody>();

    }
    private void Update()
    {
        

    }
    private void FixedUpdate()
    {

        Vector3 move = (transform.forward * input.y + transform.right * input.x).normalized;

        playerRigitbody.MovePosition(playerRigitbody.position + move * playerSpeed * Time.fixedDeltaTime);

    }
    
    public void Jump(InputAction.CallbackContext context)
    {
        if(context.performed && GroundCheck())
        {
            playerRigitbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
    public void Crouch(InputAction.CallbackContext context)
    {
        if (context.performed)
            playerSpeed = playerSpeed / sprintCrouch;
        else if (context.canceled)
            playerSpeed = playerSpeed * sprintCrouch;
    }
    public void Move(InputAction.CallbackContext context)
    {
        input = context.ReadValue<Vector2>();   
    }
    public void OnDrawGizmos()
    {
        if(GroundCheck() == true)
            Gizmos.color = Color.green;
        else
            Gizmos.color = Color.red;
       
            Gizmos.DrawWireSphere(groundPoint.transform.position, sphere);
    }
    bool GroundCheck()
    {
        return Physics.OverlapSphere(groundPoint.transform.position, sphere , layer).Length > 0;
    }
}
