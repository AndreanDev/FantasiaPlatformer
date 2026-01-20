using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator playerAnimator;

    void Start()
    {
        playerAnimator = GetComponent<Animator>();
        if (playerAnimator == null)
        {
            Debug.LogError("Animator not found on " + gameObject.name);
        }
    }

    // Trigger Right running animation
    public void RunRightAnimation()
    {
        // Reset other triggers to avoid conflicts
        ResetAllTrigger();
        playerAnimator.SetTrigger("Right");
    }

    // Trigger Left running animation
    public void RunLeftAnimation()
    {
        ResetAllTrigger();
        playerAnimator.SetTrigger("Left");
    }

    // Trigger Jump animation
    public void JumpLeftAnimation()
    {
        ResetAllTrigger();
        playerAnimator.SetTrigger("JumpLeft");
    }

    public void JumpRightAnimation()
    {
        ResetAllTrigger();
        playerAnimator.SetTrigger("JumpRight");
    }

    // Trigger Fall animation
    public void FallAnimation()
    {
        ResetAllTrigger();
        playerAnimator.SetTrigger("Fall");
    }

    public void IdleLeftAnimation()
    {
        ResetAllTrigger();
        playerAnimator.SetTrigger("IdleLeft");
    }

    public void IdleRightAnimation()
    {
        ResetAllTrigger();
        playerAnimator.SetTrigger("IdleRight");
    }

    public void ResetAllTrigger()
    {
        playerAnimator.ResetTrigger("Right");
        playerAnimator.ResetTrigger("Left");
        playerAnimator.ResetTrigger("JumpLeft");
        playerAnimator.ResetTrigger("JumpRight");
        playerAnimator.ResetTrigger("IdleLeft");
        playerAnimator.ResetTrigger("IdleRight");
    }
}
