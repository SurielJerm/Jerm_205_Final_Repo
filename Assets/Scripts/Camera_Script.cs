using UnityEngine;
using UnityEngine.InputSystem;

public class Camera_Script : MonoBehaviour
{
    InputAction lookAction;
    InputAction clickAction;

    [SerializeField] float camSpeed = 0f;
    [SerializeField] float clamp = 0f;
    [SerializeField] float defaultRotation = 0f;
    float xRotation;
    float yRotation;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lookAction = InputSystem.actions.FindAction("Look");
        clickAction = InputSystem.actions.FindAction("Click");

        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        //Camera Movement
        Vector2 lookInput = lookAction.ReadValue<Vector2>();
        float x = lookInput.x * Time.deltaTime * camSpeed;
        float y = lookInput.y * Time.deltaTime * camSpeed;
        
        yRotation += x;
        xRotation -= y;
        xRotation = Mathf.Clamp(xRotation, -clamp, clamp);
        transform.rotation = Quaternion.Euler(xRotation + defaultRotation, yRotation, 0f);

    }

    void FixedUpdate()
    {
        //Click
        if (clickAction.IsPressed())
        {
            Select();
        }
    }

    void Select()
    {
        Ray selectRay = Camera.main.ViewportPointToRay(new Vector3 (0.5f, 0.5f, 0f));
        RaycastHit selectHit = new RaycastHit();

        if (Physics.Raycast(selectRay, out selectHit))
        {
            Debug.Log("Selected:" + selectHit.collider.gameObject.name);
        }
    }
}
