using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour , IKitchenObjectParent

{
    public static Player Instance {  get; private set; }
    [SerializeField] private float speed;
    [SerializeField] GameInput gameInput;
    Vector3 moveDir;
    bool isWalking;
    bool canMove;
    Vector3 lastPosition;
    private KitchenObjectName kitchenObjectName;
    [SerializeField] private Transform holdingPoint;
    private BaseCounter baseCounter;
    public event EventHandler<OnSelectedCounterEventArgs> OnSelectedCounter;
    public event EventHandler OnPickupObject;
    public class OnSelectedCounterEventArgs : EventArgs
    {
        public BaseCounter baseCounter;
    }
    private void Awake()
    {
        if (Instance != null)
        {
            Debug.Log("it is not correct");
        }
        Instance = this;
    }
    private void Start()
    {
        gameInput.OnInteract += GameInput_OnInteract;
        gameInput.OnInteractAlternative += GameInput_OnInteractAlternative;
    }

    private void GameInput_OnInteractAlternative(object sender, EventArgs e)
    {
        if (KitchenGameManager.Instance.IsGameStarts())
        {
            if (baseCounter != null)
            {
                baseCounter.IntractionAlternative(this);
            }
        }
        
    }

    private void GameInput_OnInteract(object sender, System.EventArgs e)
    {
        if (KitchenGameManager.Instance.IsGameStarts())
        {
            if (baseCounter != null)
            {
                baseCounter.Intraction(this);
            }
        }
    }
            

    void Update()
    {
        HandleMovement();
        HandleInteractions();

    }

    private void HandleMovement()
    {
        Vector2 movement = gameInput.HandlePlayerMovement();
        moveDir = new Vector3(movement.x, 0, movement.y);
        transform.forward = Vector3.Slerp(transform.forward, moveDir, speed * Time.deltaTime);
        moveDir = moveDir.normalized;
        isWalking = moveDir != Vector3.zero;
        if (moveDir != Vector3.zero)
        {
            lastPosition = moveDir;
        }
        canMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * 2f, 0.7f, moveDir, Time.deltaTime * speed);
        if (!canMove)
        {
            Vector3 moveDirX = new Vector3(moveDir.x, 0, 0);
            canMove = moveDir.x != 0 && !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * 2f, 0.7f, moveDirX, Time.deltaTime * speed);
            if (canMove)
            {
                moveDir = moveDirX;
            }
            else
            {
                Vector3 moveDirY = new Vector3(0, 0, moveDir.y);
                canMove = moveDir.z != 0 && !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * 2f, 0.7f, moveDirY, Time.deltaTime * speed);
                if (canMove)
                {
                    moveDir = moveDirY;
                }
            }

        }
        if (canMove)
        {
            transform.position += moveDir * Time.deltaTime * speed;
        }
        HandleInteractions();
    }

    private void HandleInteractions()
    {
        if (Physics.Raycast(transform.position, lastPosition, out RaycastHit raycastHit, 2f))
        {
            if (raycastHit.transform.TryGetComponent(out BaseCounter counterInteraction))
            {
                if (counterInteraction != baseCounter)
                {
                    SetSelectedCounter(counterInteraction);
                }
                
            }
            else
            {
                SetSelectedCounter(null);
            }
            
            
        }
        else
        {
            SetSelectedCounter(null);
        }


    }
    private void SetSelectedCounter(BaseCounter baseCounter)
    {
        this.baseCounter = baseCounter;
        OnSelectedCounter?.Invoke(this, new OnSelectedCounterEventArgs
        {
            baseCounter = baseCounter
        });

    }
    public bool IsWalking()
    {
        return isWalking;
    }


    public void SetKitchenObjectName(KitchenObjectName kitchenObjectName)
    {
        this.kitchenObjectName = kitchenObjectName;
        if (this.kitchenObjectName != null)
        {
            OnPickupObject?.Invoke(this , EventArgs.Empty); 
        }
    }
    public KitchenObjectName GetKitchenObjectName()
    {
        return kitchenObjectName;
    }
    public void ClearKitchenObject()
    {
        kitchenObjectName = null;
    }
    public bool HasKitchenObject()
    {
        return kitchenObjectName != null;
    }
    public virtual Transform SetPositionForObjectToFollow()
    {
        return holdingPoint;
    }
}
