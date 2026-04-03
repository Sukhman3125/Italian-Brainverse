using UnityEngine;
public enum ControlState { None, Keyboard, Mouse, Joystick }

public class InputState : MonoBehaviour
{
    public float mouseMovementThreshold = 0.1f;
    public float joystickDeadzone = 0.2f;

    static public ControlState currentState = ControlState.None;

    [SerializeField] GameObject[] controlIcons;

    void Update()
    {
        if (IsMouseInput())
            SetState(ControlState.Mouse);
        if (IsJoystickInput())
            SetState(ControlState.Joystick);
        if (IsKeyboardInput())
            SetState(ControlState.Keyboard);
        setIcon();
    }

    void setIcon()
    {
        if(currentState == ControlState.Mouse)
        {
            controlIcons[0].SetActive(true);
            controlIcons[1].SetActive(false);
            controlIcons[2].SetActive(false);
        }else if (currentState == ControlState.Joystick)
        {
            controlIcons[0].SetActive(false);
            controlIcons[1].SetActive(true);
            controlIcons[2].SetActive(false);
        }
        else
        {
            controlIcons[0].SetActive(false);
            controlIcons[1].SetActive(false);
            controlIcons[2].SetActive(true);
        }
    }

    void SetState(ControlState newState)
    {
        if (newState == currentState)
            return;

        currentState = newState;

        switch (currentState)
        {
            case ControlState.Mouse:
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                break;

            case ControlState.Keyboard:
            case ControlState.Joystick:
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
                break;
        }
    }

    bool IsKeyboardInput()
    {
        return Input.anyKeyDown && !IsMouseButton() &&!IsJoystickInput();
    }

    bool IsMouseInput()
    {
        return Mathf.Abs(Input.GetAxis("Mouse X")) > mouseMovementThreshold ||
               Mathf.Abs(Input.GetAxis("Mouse Y")) > mouseMovementThreshold ||
               Mathf.Abs(Input.GetAxis("Mouse ScrollWheel")) > 0.05f ||
               IsMouseButton();
    }

    bool IsMouseButton()
    {
        return Input.GetMouseButtonDown(0) ||
               Input.GetMouseButtonDown(1) ||
               Input.GetMouseButtonDown(2);
    }

    bool IsJoystickInput()
    {
        for (int i = 0; i < 20; i++)
        {
            if (Input.GetKey("joystick button " + i))
                return true;
        }

        string[] axes = new string[]
        {
            "Joystick left X", "Joystick left Y",
            "Joystick right X", "Joystick right Y",
            "Dpad X", "Dpad Y",
            "Trigger Left", "Trigger Right"
        };

        foreach (var axis in axes)
        {
            float value = Input.GetAxis(axis);
            if (Mathf.Abs(value) > joystickDeadzone)
                return true;
        }

        return false;
    }
}
