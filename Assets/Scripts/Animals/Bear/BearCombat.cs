using System;
using UnityEngine;

public class BearCombat : MonoBehaviour
{
    public event Action AttackFinished; //calls all actions assigned to that variable when the combat animation is finished.
    public bool isAttacking;
    public Animator animator;
    public float BearAttackDamage;
    private GameObject currentTarget;
    
    public void Attack(GameObject target)
    {
        this.isAttacking = true;
        currentTarget = target;
        this.animator.SetTrigger("Attacking");
    }

    public void OnAnimationAttack() //called by the animation itself when the bear attacks.
    {
        if (this.currentTarget.TryGetComponent<HealthManager>(out HealthManager manager))
        {
            manager.TakeDamage(BearAttackDamage, "The angry bear");
            return;
        }
        Debug.LogWarning("no health manager was found");
        return;
    }

    public void OnAnimationEnd()
    {
        this.AttackFinished.Invoke();
    }
}