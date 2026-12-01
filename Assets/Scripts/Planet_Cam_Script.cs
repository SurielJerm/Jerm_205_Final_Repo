using UnityEngine;
using UnityEngine.InputSystem;

public class Planet_Cam_Script : MonoBehaviour
{
    public Camera MainCam;
    public GameObject Pointer;
    public GameObject Pointer2;

    InputAction rightClickAction;
    InputAction cursorAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rightClickAction = InputSystem.actions.FindAction("RightClick");
        cursorAction = InputSystem.actions.FindAction("Point");
    }

    // Update is called once per frame
    void Update()
    {
        CursorMovement();
        
        //Exit Planet Cam
        if (rightClickAction.IsPressed())
        {
            MainCam.gameObject.SetActive(true);
            Pointer.SetActive(true);
            gameObject.SetActive(false);
            Pointer2.SetActive(false);
        }
    }

    void CursorMovement()
    {
        Vector2 cursorInput = cursorAction.ReadValue<Vector2>();
        Debug.Log(cursorInput);
        float x = cursorInput.x;
        float y = cursorInput.y;
        Pointer2.transform.position = new Vector3(x, y, 0f);

        Cursor.visible = false;
    }
}
