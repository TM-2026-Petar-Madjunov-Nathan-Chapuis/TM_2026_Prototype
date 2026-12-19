using TM.Player;
using Unity.Behavior;
using UnityEngine;

public class BearSensor : MonoBehaviour
{
    [SerializeField] private float maxSeeingDistance;
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private float AggressiveMaxRadius;
    [SerializeField] private float AggressiveTriggerRadius;
    [SerializeField] private float AttackRange;
    [SerializeField] private float WanderRadius;
    private BehaviorGraphAgent behaviorGraphAgent;
    private float timer;
    private GameObject player;
    private Vector3 basePosition;

    void Start()
    {
        this.player = FindAnyObjectByType<PlayerController>().gameObject;
        this.behaviorGraphAgent = this.GetComponent<BehaviorGraphAgent>();
        this.basePosition = this.transform.position;
        this.behaviorGraphAgent.SetVariableValue("WanderRadius", WanderRadius);
        this.behaviorGraphAgent.SetVariableValue("AggressiveMaxRadius", AggressiveMaxRadius);
        this.behaviorGraphAgent.SetVariableValue("AttackRange", AttackRange);
        this.behaviorGraphAgent.SetVariableValue("AggressiveTriggerRadius", AggressiveTriggerRadius);
        this.behaviorGraphAgent.SetVariableValue("Player", player);
        this.behaviorGraphAgent.SetVariableValue("basePosition", basePosition);
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer < 0.2f) 
            return;
        UpdateSensors();
        timer = 0;   
    }
    private void UpdateSensors()
    {
        float distance = Vector3.Distance(player.transform.position, this.transform.position);
        float distanceFromBasePosition = Vector3.Distance(player.transform.position, basePosition);
        bool outsideAggressiveMaxRadius = distanceFromBasePosition > AggressiveMaxRadius;

        this.behaviorGraphAgent.SetVariableValue("CanSeePlayer",  CheckIfPlayerIsInSight(distance));
        this.behaviorGraphAgent.SetVariableValue("PlayerDistance", distance);
        this.behaviorGraphAgent.SetVariableValue("DistanceFromBasePos", distanceFromBasePosition);
        this.behaviorGraphAgent.SetVariableValue("PlayerIsMoving", (bool)(player.GetComponent<CharacterController>().velocity.magnitude > 0.01f));
        this.behaviorGraphAgent.SetVariableValue("AttackRange", AttackRange);

        if (outsideAggressiveMaxRadius) this.behaviorGraphAgent.SetVariableValue("IsAggressive", false);
    }

    public bool IsPlayerWithinAggressiveMaxRadius()
    {
        return Vector3.Distance(player.transform.position, basePosition) <= AggressiveMaxRadius;
    }

    public bool CheckIfPlayerIsInSight(float dis)
    {
        if (dis > maxSeeingDistance) return false; //player too far
        Ray ray = new Ray(this.transform.position, player.transform.position - this.transform.position);
        Debug.DrawLine(this.transform.position, player.transform.position, Color.azure);
        if (Physics.Raycast(ray, out RaycastHit hit, dis, layerMask))
        {
            return false; //something hit, meaning the player isnt in sight
        }
        return true;
    }
}
