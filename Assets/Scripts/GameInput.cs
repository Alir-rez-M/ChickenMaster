using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }
    GameInputes gameInputes ;
    public event EventHandler OnInteract;
    public event EventHandler OnInteractAlternative;
    public event EventHandler OnPause;
    public enum Bindings
    {
        MoveForwardKey,
        MoveBackKey,
        MoveRightKey,
        MoveLeftKey,
        InteractKey,
        CuttingKey,
        PauseKey
    }
    public Bindings bindings;
    
    private void Awake()
    {
        if ( Instance != null)
        {
            Instance = null;
        }
        Instance = this;
        gameInputes = new GameInputes();
        gameInputes.Player.Enable();
        gameInputes.Player.Interact.performed += Interact_performed;
        gameInputes.Player.InteractAlternative.performed += InteractAlternative_performed;
        gameInputes.Player.Pause.performed += Pause_performed;
    }

    private void OnDestroy()
    {
        gameInputes.Player.Interact.performed -= Interact_performed;
        gameInputes.Player.InteractAlternative.performed -= InteractAlternative_performed;
        gameInputes.Player.Pause.performed -= Pause_performed;
        gameInputes.Dispose();
    }

    private void Pause_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnPause?.Invoke(this , EventArgs.Empty);
    }

    private void InteractAlternative_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnInteractAlternative?.Invoke(this,EventArgs.Empty);
    }

    private void Interact_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnInteract?.Invoke(this, EventArgs.Empty);
    }
   
    public string GetBindingKey(Bindings bindings)
    {
        switch (bindings)
        {
            default:
            case Bindings.MoveForwardKey:
                return gameInputes.Player.WASD.bindings[1].ToDisplayString();
            case Bindings.MoveBackKey:
                return gameInputes.Player.WASD.bindings[2].ToDisplayString();
            case Bindings.MoveRightKey:
                return gameInputes.Player.WASD.bindings[3].ToDisplayString();
            case Bindings.MoveLeftKey:
                return gameInputes.Player.WASD.bindings[4].ToDisplayString();
            case Bindings.InteractKey:
                return gameInputes.Player.Interact.bindings[0].ToDisplayString();
            case Bindings.CuttingKey:
                return gameInputes.Player.InteractAlternative.bindings[0].ToDisplayString();
            case Bindings.PauseKey:
                return gameInputes.Player.Pause.bindings[0].ToDisplayString();
                

        }
    }
    public void RibindingsKeys(Bindings bindings , Action action)
    {
        gameInputes.Player.Disable();
        InputAction inputAction = new InputAction();

        int keyIndex;

        switch (bindings)
        {
            default:
            case Bindings.MoveForwardKey:
                inputAction = gameInputes.Player.WASD;
                keyIndex = 1;
                break;
            case Bindings.MoveBackKey:
                inputAction = gameInputes.Player.WASD;
                keyIndex = 2;
                break;
            case Bindings.MoveLeftKey:
                inputAction = gameInputes.Player.WASD;
                keyIndex = 3;
                break;
            case Bindings.MoveRightKey:
                inputAction = gameInputes.Player.WASD;
                keyIndex = 4;
                break;
            case Bindings.InteractKey:
                inputAction = gameInputes.Player.Interact;
                keyIndex = 0;
                break;
            case Bindings.CuttingKey:
                inputAction = gameInputes.Player.InteractAlternative;
                keyIndex = 0;
                break;
            case Bindings.PauseKey:
                inputAction = gameInputes.Player.Pause;
                keyIndex = 0;
                break;




        }
        inputAction.PerformInteractiveRebinding(keyIndex).OnComplete(callback =>
        {
            callback.Dispose();
            action();
            gameInputes.Player.Enable();


        }).Start();
    }
    public Vector2 HandlePlayerMovement()
    {
        Vector2 movement = gameInputes.Player.WASD.ReadValue<Vector2>();
        movement = movement.normalized;
        return movement;
    }
}
