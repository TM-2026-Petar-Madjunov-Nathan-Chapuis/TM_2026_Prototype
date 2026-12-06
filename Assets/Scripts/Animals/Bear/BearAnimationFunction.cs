using UnityEngine;

public class BearAnimationFunction : MonoBehaviour
{
    public BearCombat bearCombat;
    public void OnAnimationEnd()
    {
        bearCombat.OnAnimationEnd();
    }
    public void OnAnimationAttack()
    {
        bearCombat.OnAnimationAttack();
    }
}
