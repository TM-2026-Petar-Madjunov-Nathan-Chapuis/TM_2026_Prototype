using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "WaitsWhileTurningTowardsAndCheckAggresive", story: "[Agent] Waits For [Seconds] While Turning Towards [Target] And Checking [Aggressive] From [Range]", category: "Action", id: "b9e232aaa17852dd474ceb3d2a98f749")]
public partial class WaitsWhileTurningTowardsAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<float> Seconds;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<bool> Aggressive;

    [SerializeReference] public BlackboardVariable<float> Range;

    private float time;
    private BearSensor bearSensor;

    protected override Status OnStart()
    {
        if (Agent.Value == null || Target.Value == null)
            return Status.Failure;

        if (!Agent.Value.TryGetComponent(out bearSensor))
        {
            Debug.LogError("BearSensor component is missing from the agent.");
            return Status.Failure;
        }

        time = 0f;

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Agent.Value == null || Target.Value == null)
            return Status.Failure;

        Vector3 direction = Target.Value.transform.position - Agent.Value.transform.position;
        direction.y = 0;//ignore the height difference. for now.

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(direction);
            Agent.Value.transform.rotation = Quaternion.RotateTowards(Agent.Value.transform.rotation, targetRot, 120f * Time.deltaTime); //smoothly rotate the agent at 120degress second.          
        }

        if((Target.Value.transform.position - Agent.Value.transform.position).sqrMagnitude <= Range.Value * Range.Value)
        {
            if (!Aggressive.Value && bearSensor.IsPlayerWithinAggressiveMaxRadius())
            {
                Aggressive.Value = true;
                Agent.Value.GetComponent<AudioSource>().PlayOneShot(SoundsManager.Instance.bearAggroSound);
            }

            return Status.Success;
        }

        time += Time.deltaTime;
        if (time > Seconds.Value) return Status.Success;
        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

