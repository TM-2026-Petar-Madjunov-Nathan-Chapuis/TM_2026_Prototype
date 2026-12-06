using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;

public class BearController : MonoBehaviour
{
    [SerializeField] private float aggroSpeed; //flee speed is 2 of the blend tree
    [SerializeField] private float normalSpeed; //normal speed is 1 of the blend tree
    private Animator animator;
    private NavMeshAgent navMeshAgent;
    private static readonly int SpeedMagnitudeHash = Animator.StringToHash("SpeedMagnitude"); // better performance according to unity UNT0041 warning (store hash reference to parameter rather than repeated id lookup)

    void Start()
    {
        navMeshAgent = this.GetComponent<NavMeshAgent>();
        animator = this.GetComponentInChildren<Animator>();
        this.GetComponent<BehaviorGraphAgent>().SetVariableValue("normalSpeed", normalSpeed);
        this.GetComponent<BehaviorGraphAgent>().SetVariableValue("aggroSpeed", aggroSpeed);
    }
    void Update()
    {
        float magnitude = Math.Clamp(navMeshAgent.velocity.magnitude, 0, aggroSpeed); 

        if (magnitude <= normalSpeed) magnitude = magnitude / normalSpeed; //gives 0 - 1 when value under normal speed
        else if (magnitude > normalSpeed) magnitude = (magnitude - normalSpeed) / (aggroSpeed - normalSpeed) + 1; // gives 1 - 2 when value above normal speed¨
        
        if (magnitude < 0.25f)
        {
            magnitude = 0;
        }
        animator.SetFloat(SpeedMagnitudeHash, magnitude);
    }
}
