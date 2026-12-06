using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "NavMeshStop", story: "[Target] stops", category: "Action", id: "e7b18eec9ece0b369dcbaee2dde35be3")]
public partial class NavMeshStopAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Target.Value.TryGetComponent(out NavMeshAgent agent))
        {
            agent.isStopped = true;
            agent.ResetPath();
            return Status.Success;
        }
        return Status.Failure;
    }

    protected override void OnEnd()
    {
    }
}

