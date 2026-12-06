using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "TurnTowardsGameObject", story: "[Agent] Turns Towards [Target]", category: "Action/Navigation", id: "")]
public partial class TurnTowardsGameObjectAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    protected override Status OnStart()
    {
        if (Agent.Value == null || Target.Value == null) return Status.Failure;
        Agent.Value.GetComponent<NavMeshAgent>().updateRotation = false;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Vector3 direction = Target.Value.transform.position - Agent.Value.transform.position;
        direction.y = 0;//ignore the height difference. for now.

        Quaternion targetRot = Quaternion.LookRotation(direction);
        Agent.Value.transform.rotation = Quaternion.RotateTowards(Agent.Value.transform.rotation, targetRot, 120f * Time.deltaTime); //smoothly rotate the agent at 120degress second.
        
        if (Quaternion.Angle(Agent.Value.transform.rotation, targetRot) < 1f) return Status.Success; // close enough that its success
        return Status.Running;
    }

    protected override void OnEnd()
    {
        Agent.Value.GetComponent<NavMeshAgent>().updateRotation = true;
    }
}

