using UnityEngine;
using UnityEngine.InputSystem;
public class VibrationManager : MonoBehaviour
{
    public InputState InputState;
    private void Vibrate(float lowFreq, float highFreq, float duration)
    {
        var gamepad = Gamepad.current;
        if (gamepad != null && InputState.currentState == ControlState.Joystick)
        {
            gamepad.SetMotorSpeeds(lowFreq, highFreq);
            Invoke(nameof(stopVibration), duration);
        }
    }

    public void VibrateSelect() 
    {
        Vibrate(0.5f, 0.5f, 0.12f);
    }

    public void VibrateNavigate() 
    {
        Vibrate(0.15f, 0.15f, 0.07f);
    }


    private void OnApplicationQuit()
    {
        stopVibration();
    }

    private void OnDisable()
    {
        stopVibration();
    }

    public void  stopVibration()
    {
        Gamepad.current?.SetMotorSpeeds(0, 0);
    }
}
