using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuttingAnimation : MonoBehaviour
{
    [SerializeField] CuttingCounter cuttingCounter;
    Animator animator;
    private void Start()
    {
        animator = GetComponent<Animator>();
        cuttingCounter.OnCutAnimation += CuttingCounter_OnCutAnimation;

    }

    private void CuttingCounter_OnCutAnimation(object sender, System.EventArgs e)
    {
        animator.SetTrigger("Cut");
    }
}
