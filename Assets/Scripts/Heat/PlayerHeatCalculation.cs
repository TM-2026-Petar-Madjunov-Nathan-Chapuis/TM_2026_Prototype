using System;
using System.Collections.Generic;
using TM.Player;
using UnityEngine;

public class PlayerHeatCalculation : MonoBehaviour
{
    [SerializeField] private GameObject player;
    private readonly List<IHeatObject> heatGeneratingObjects = new List<IHeatObject>();
    [SerializeField] private float maxHeat;

    void Start()
    {
        MonoBehaviour[] monoBehaviours = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        foreach (MonoBehaviour monobehavior in monoBehaviours)
        {
            if (monobehavior is IHeatObject heatObject)
            {
                RegisterHeatObject(heatObject);
            }
        }
    }

    public void RegisterHeatObject(IHeatObject heatObject)
    {
        if (heatObject != null && !heatGeneratingObjects.Contains(heatObject))
        {
            heatGeneratingObjects.Add(heatObject);
        }
    }

    public void UnregisterHeatObject(IHeatObject heatObject)
    {
        heatGeneratingObjects.Remove(heatObject);
    }

    public float CalculateAmbientHeat(float baseAmbientTemperature)
    {
        Vector3 playerPos = this.player.transform.position;

        float heat = 0f;
        foreach (IHeatObject heatObject in heatGeneratingObjects)
        {
            Vector3 offset = heatObject.gameObject.transform.position - playerPos;

            if (heatObject.temp != null)
            {
                heat += (float)heatObject.temp / (1f + offset.sqrMagnitude); //basically distance squared disatnce*distance      
            }
        }
        heat = Math.Clamp(heat, 0, maxHeat);
        return baseAmbientTemperature + heat;
    }
}
