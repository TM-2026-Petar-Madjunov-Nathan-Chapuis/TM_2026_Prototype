using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ChasePlayer", story: "[Agent] chases [Target] at [Speed] until [AttackRange]", category: "Action", id: "96313037a4c53e8671d5acea88d7ac5a")]
public partial class ChasePlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> Speed;
    [SerializeReference] public BlackboardVariable<float> AttackRange;
    private NavMeshAgent agent;
    private float pathUpdateTimer; 
    private const float pathUpdateTimerThreshold = 0.05f;

    protected override Status OnStart()
    {
        if (Target.Value == null)
        {
            Debug.LogError("Target is null!");
            return Status.Failure;
        }
        agent = Agent.Value.GetComponent<NavMeshAgent>();
        pathUpdateTimer = 0f;
        agent.isStopped = false;
        agent.autoBraking = false;
        Agent.Value.GetComponentInChildren<Animator>().SetBool("Running", true);
        agent.speed = Speed.Value;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        pathUpdateTimer += Time.deltaTime;

        Vector3 targetPosition = Target.Value.transform.position;
        Vector3 offset = targetPosition - agent.transform.position;
        offset.y = 0f; //keep 2d distance

        if (offset.sqrMagnitude <= AttackRange.Value * AttackRange.Value)
        {
            agent.isStopped = true;
            agent.velocity = new Vector3(0,0,0);
            agent.ResetPath();
            return Status.Success;
        }

        if (pathUpdateTimer > pathUpdateTimerThreshold)
        {
            pathUpdateTimer = 0;
            NavMeshHit hit;
            if (!NavMesh.SamplePosition(targetPosition, out hit, 5f, NavMesh.AllAreas))
            {
                return Status.Failure;
            }
            agent.SetDestination(hit.position);
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
        agent.isStopped = true;
        agent.ResetPath();
    }
}

