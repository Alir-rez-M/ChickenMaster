using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoveCounter : BaseCounter ,IProgressBar
{
    [SerializeField] FriedMeatSO friedMeatSO;
    [SerializeField] BurnedMeatSO burnedMeatSO;
    public event EventHandler<OnCookingVisualEventArgs> OnSoundEffect;
    float soundTimer;
    float soundTimerMax = 0.5f;
    private float cookingDuration;
    public CookeState state;
    BurnedMeatSO getburnedMeatSO;
    FriedMeatSO getfriedMeatSO;
    public event EventHandler<OnCookingVisualEventArgs> OnCookingVisual;
    public class OnCookingVisualEventArgs : EventArgs
    {
        public CookeState state;    
    }
    public event EventHandler<IProgressBar.OnProgressBarEventArgs> OnProgressBar;
    float burnedTime;
    public enum CookeState
    {
        Idel,
        FryingMeat,
        FriedMeat,
        MeatBurned

    }
    public override void Intraction(Player player)
    {
        if (!HasKitchenObject())
        {
            state = CookeState.Idel;
            if (player.HasKitchenObject() && GetCookedMeatRecip(player.GetKitchenObjectName().GetKitchenObjectsSO()))
            {
                
                player.GetKitchenObjectName().SetKitchenObjectParent(this);
                state = CookeState.FryingMeat;
                
            }
        }
        else
        {
            if (player.HasKitchenObject())
            {
                if (player.GetKitchenObjectName().TryGetPlate(out PlateObject plateObject))
                {
                    if (plateObject.TryGetIngredients(GetKitchenObjectName().GetKitchenObjectsSO()))
                    {

                        GetKitchenObjectName().DestroySelf();
                        state = CookeState.Idel;
                        OnCookingVisual?.Invoke(this, new OnCookingVisualEventArgs
                        {
                            state = state
                        });
                        OnProgressBar?.Invoke(this, new IProgressBar.OnProgressBarEventArgs
                        {
                            progress = 0f
                        });
                    }

                }

            }

            else
            {
                GetKitchenObjectName().SetKitchenObjectParent(player);
                state = CookeState.Idel;
                OnCookingVisual?.Invoke(this, new OnCookingVisualEventArgs
                {
                    state = state
                });
                OnProgressBar?.Invoke(this, new IProgressBar.OnProgressBarEventArgs
                {
                    progress = 0f
                });
            }
        }
    }

    void Update()
    {
        
        if (HasKitchenObject())
        {
            switch (state)
            {
                case CookeState.Idel:
                    OnCookingVisual?.Invoke(this, new OnCookingVisualEventArgs
                    {
                        state = state
                    });
                    soundTimer -= Time.deltaTime;
                    if (soundTimer <= 0f)
                    {
                        soundTimer = soundTimerMax;
                        OnSoundEffect?.Invoke(this, new OnCookingVisualEventArgs
                        {
                            state = state
                        });
                    }

                    break;
                case CookeState.FryingMeat:
                    soundTimer -=Time.deltaTime;
                    if (soundTimer <= 0f)
                    {
                        soundTimer = soundTimerMax;
                        OnSoundEffect?.Invoke(this, new OnCookingVisualEventArgs
                        {
                            state = state
                        });
                    }
                    
                    cookingDuration += Time.deltaTime;
                    getfriedMeatSO = GetFriedMeatSO(GetKitchenObjectName().GetKitchenObjectsSO());
                    OnCookingVisual?.Invoke(this, new OnCookingVisualEventArgs
                    {
                        state = state
                    });
                    
                        
                    
                    OnProgressBar?.Invoke(this, new IProgressBar.OnProgressBarEventArgs
                    {
                        progress = cookingDuration / friedMeatSO.cookingDuration
                    });
                    if (cookingDuration >= getfriedMeatSO.cookingDuration)
                    {
                        GetKitchenObjectName().DestroySelf();
                        KitchenObjectName.ResponeKitchenObject(friedMeatSO.CookedMeat , this);
                        state = CookeState.FriedMeat;
                        getburnedMeatSO = GetBurnedMeatSO(GetKitchenObjectName().GetKitchenObjectsSO());
                        burnedTime = 0;
                        cookingDuration = 0;
                    }
                    break;
                case CookeState.FriedMeat:
                    burnedTime += Time.deltaTime;
                    OnCookingVisual?.Invoke(this, new OnCookingVisualEventArgs
                    {
                        state = state
                    });
                    soundTimer -= Time.deltaTime;
                    if (soundTimer <= 0f)
                    {
                        soundTimer = soundTimerMax;
                        OnSoundEffect?.Invoke(this, new OnCookingVisualEventArgs
                        {
                            state = state
                        });
                    }
                    OnProgressBar?.Invoke(this, new IProgressBar.OnProgressBarEventArgs
                    {
                        progress = burnedTime / getburnedMeatSO.burnedMeatDuration
                    });
                    if (burnedTime > getburnedMeatSO.burnedMeatDuration)
                    {
                        GetKitchenObjectName().DestroySelf();
                        KitchenObjectName.ResponeKitchenObject(getburnedMeatSO.burnedMeat, this);
                        state = CookeState.MeatBurned;
                    }
                    break;
                case CookeState.MeatBurned:
                    {
                        OnCookingVisual?.Invoke(this, new OnCookingVisualEventArgs
                        {
                            state = CookeState.MeatBurned
                        });
                        soundTimer -= Time.deltaTime;
                        if (soundTimer <= 0f)
                        {
                            soundTimer = soundTimerMax;
                            OnSoundEffect?.Invoke(this, new OnCookingVisualEventArgs
                            {
                                state = state
                            });
                        }
                        burnedTime = 0;
                        cookingDuration = 0;
                        break;
                    }
                    


                    
            }
        }
    }
    private FriedMeatSO GetFriedMeatSO(KitchenObjectsSO kitchenObjectsSO)
    {
        if (friedMeatSO.unCookedMeat == kitchenObjectsSO)
        {
            return friedMeatSO;
        } 
        return null;
    }
    private BurnedMeatSO GetBurnedMeatSO(KitchenObjectsSO kitchenObjectsSO)
    {
        if (burnedMeatSO.cookedMeat == kitchenObjectsSO)
        {
            return burnedMeatSO;
        }
        return null;
    } 
    private KitchenObjectsSO GetBurnedMeat(KitchenObjectsSO kitchenObjectsSO)
    {
        BurnedMeatSO burnedMeatSO = GetBurnedMeatSO(kitchenObjectsSO);
        if (burnedMeatSO != null)
        {
            return burnedMeatSO.burnedMeat;
        }  
        return null;
    }
    private KitchenObjectsSO GetCookedMeat (KitchenObjectsSO cookedMeatSO)
    {
        FriedMeatSO friedMeatSO = GetFriedMeatSO(cookedMeatSO);
        if (friedMeatSO != null)
        {
            return friedMeatSO.CookedMeat;
        }
        else
        {
            return null;
        }
    }
    private bool GetCookedMeatRecip(KitchenObjectsSO cookedMeatSO)
    {
        FriedMeatSO friedMeatSO = GetFriedMeatSO(cookedMeatSO);
        if (friedMeatSO != null)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    private bool GetBurnedMeatRecip(KitchenObjectsSO cookedMeatSO)
    {
        BurnedMeatSO burnedMeatSO  = GetBurnedMeatSO(cookedMeatSO);
        if (friedMeatSO != null)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    
}
