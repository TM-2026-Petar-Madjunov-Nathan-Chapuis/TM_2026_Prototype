using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Attack", story: "[Agent] attacks [Target]", category: "Action", id: "c77ce9f5ba86bf583c8b8a5a4994bfd7")]
public partial class AttackAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    private HealthManager manager;
    private Animator animator;
    private bool attackFinished;
    private BearCombat combat;

    protected override Status OnStart()
    {
        Animator component = Agent.Value.GetComponentInChildren<Animator>();
        if (component == null)
        {
            Debug.Log("no animatior on bear");
            return Status.Failure;
        }
        if (!Target.Value.TryGetComponent<HealthManager>(out HealthManager healthManager))
        {
            Debug.Log("no healthamanger on bear");
            return Status.Failure;
        }
        if (!Agent.Value.TryGetComponent<BearCombat>(out BearCombat bearCombat ))
        {
            Debug.Log("no bearcombat on bear");
            return Status.Failure;
        }
        bearCombat.AttackFinished += OnAttackFinished; //registers atttack
        combat = bearCombat;
        combat.Attack(Target.Value);
        manager = healthManager;
        animator = component;
        attackFinished = false;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (attackFinished) return Status.Success;
        return Status.Running;
    }

    private void OnAttackFinished() //gets called when animation ended
    {
        attackFinished = true;
    }

    protected override void OnEnd()
    {
        if (combat == null)
            return;
        combat.AttackFinished -= OnAttackFinished;
    }
}

