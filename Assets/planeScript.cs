using UnityEngine;
using UnityEngine.InputSystem;

public class planeScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrength;
    private InputAction jumpAction;

    void Start()
    {
        jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
        jumpAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (jumpAction.WasPressedThisFrame())
        {
            myRigidbody.linearVelocity = Vector2.up * flapStrength;
        }
    }

    void OnDestroy()
    {
        jumpAction.Disable(); 
    }
}