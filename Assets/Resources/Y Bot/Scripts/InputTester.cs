using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Simple runtime logger that shows what the InputSystem_Actions
/// asset is outputting at runtime.  Attach to an empty GameObject.
/// </summary>
public class InputTester : MonoBehaviour
{
    private NewInputSystem actions;

    void Awake()
    {
        actions = new NewInputSystem();
    }

    void OnEnable()  => actions.Enable();
    void OnDisable() => actions.Disable();

    void Update()
    {
        // --- Move (WASD / Left‑Stick) ---
        Vector2 move = actions.Player.Move.ReadValue<Vector2>();
        if (move != Vector2.zero)
            Debug.Log($"MOVE: {move}");

        // --- Jump ---
        if (actions.Player.Jump.triggered)
            Debug.Log("JUMP pressed");

        // --- Attack ---
        if (actions.Player.Attack.triggered)
            Debug.Log("ATTACK pressed");
    }
}
