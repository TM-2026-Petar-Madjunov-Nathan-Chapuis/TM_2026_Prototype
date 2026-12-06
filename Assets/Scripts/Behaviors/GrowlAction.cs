using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Growl", story: "[Agent] Growls", category: "Action", id: "7a4f57acc1e673c227bb8b872ab8ade4")]
public partial class GrowlAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Debug.Log("growls");
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

