using UnityEngine;

public class Torch : MonoBehaviour, IHeatObject
{
    //generate heat and manage lit and unlit.
    public bool lit;
    private float? timer;
    public float temperature;
    public float? temp => GetTemperature();
    public ParticleSystem particleSystem;
    GameObject IHeatObject.gameObject => base.gameObject;
    private PlayerHeatCalculation heatCalculation;

    public void Light(float time)
    {
        this.lit = true;
        var emmision = this.particleSystem.emission;
        emmision.enabled = true;
        timer = time;
    }

    private void OnEnable()
    {
        heatCalculation = FindAnyObjectByType<PlayerHeatCalculation>();
        if (heatCalculation == null)
        {
            Debug.LogError("Torch could not find a playerheatcaculation");
            return;
        }

        heatCalculation.RegisterHeatObject(this);
    }

    private void OnDisable()
    {
        if (heatCalculation != null)
        {
            heatCalculation.UnregisterHeatObject(this);
            heatCalculation = null;
        }
    }

    private void Update()
    {
        if (timer != null)
        {
            if (timer > 0) { timer-= Time.deltaTime; return; }
            this.lit = false;
            var emmision = this.particleSystem.emission;
            emmision.enabled = false;
            timer = null;
        }
    }
    public float? GetTemperature()
    {
        if (this.lit) return this.temperature;
        else return null;
    }
}