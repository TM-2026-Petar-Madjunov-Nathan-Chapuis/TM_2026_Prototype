using TM.Player;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.VFX;

public class Weather : MonoBehaviour
{
    public WeatherState weatherState;
    public PlayerCamera playerCamera;
    [ColorUsage(true, true)]
    public Color weatherProbabilities; //r = clear, g = snowing, b = snowstorm, a  = whiteday

    public float weatherChangeTimer;
    public Material clear;
    public Material whiteDay;
    public VisualEffect snowVFX;
    public VisualEffect fogVFX;
    public AudioSource audioSource;
    public AudioSource instantSource;
    public UniversalRenderPipelineAsset asset;
    public Light sun;
    private float orinigalShadowDistance;
    private float timer = 0f;
    private float gustsTimer = 0f;
    private int snowSpawnRate;
    private bool playerIsInCave;

    void Awake()
    {
        orinigalShadowDistance = asset.shadowDistance;
    }

    private void Start()
    {
        ChangeWeather();
    }

    void OnDisable()
    {
        asset.shadowDistance = orinigalShadowDistance;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > weatherChangeTimer)
        {
            ChangeWeather();
            timer = 0f;
            Debug.Log("weather changed");
        }
        if (this.weatherState == WeatherState.Snowing || this.weatherState == WeatherState.SnowStorm)
        {
            gustsTimer += Time.deltaTime;
            if (gustsTimer > 20 && Random.Range(0, 1) > 0.92f)
            {
                this.gustsTimer = 0;
                instantSource.PlayOneShot(Random.Range(0, 1f) < 0.5f ? SoundsManager.Instance.wind1 : SoundsManager.Instance.wind2);
            }            
        }
    }
    private void ChangeWeather()
    {
        float clear = Mathf.Max(0f, weatherProbabilities.r);
        float snowing = Mathf.Max(0f, weatherProbabilities.g);
        float snowstorm = Mathf.Max(0f, weatherProbabilities.b);
        float whiteDay = Mathf.Max(0f, weatherProbabilities.a);
        float total = clear + snowing + snowstorm + whiteDay;

        if (total <= 0f)
            return;

        float roll = Random.Range(0f, total);
        if (roll < clear)                            weatherState = WeatherState.Clear;
        else if (roll < clear + snowing)             weatherState = WeatherState.Snowing;
        else if (roll < clear + snowing + snowstorm) weatherState = WeatherState.SnowStorm;
        else                                         weatherState = WeatherState.WhiteDay;

        this.ApplyWeather();
    }

    public void SetPlayerInCave(bool isInCave)
    {
        if (playerIsInCave == isInCave)
        {
            return;
        }

        playerIsInCave = isInCave;
        snowVFX.SetInt("SpawnRate", playerIsInCave ? 0 : snowSpawnRate);
        snowVFX.Reinit();
    }

    private void SetSnowSpawnRate(int spawnRate)
    {
        snowSpawnRate = spawnRate;
        snowVFX.SetInt("SpawnRate", playerIsInCave ? 0 : snowSpawnRate);
    }

    private void ApplyWeather()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.sun = sun;
        RenderSettings.ambientLight = new Color(230f / 255f, 249f / 255f, 249f / 255f, 1f); //its hdr color so need those division.
        sun.shadowStrength = 0.2f;
        RenderSettings.reflectionBounces = 5;
        RenderSettings.fog = false;
        fogVFX.SetFloat("spawnRate", 100);
        asset.shadowDistance = 10;

        if (this.weatherState == WeatherState.Clear)
        {
            RenderSettings.skybox = clear;
            SetSnowSpawnRate(0);
            audioSource.clip = SoundsManager.Instance.normalWind;

            sun.intensity = 2;
            sun.bounceIntensity = 1f;
            sun.shadowStrength = 1f;
            sun.colorTemperature = 5000;

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;
            RenderSettings.reflectionBounces = 1;
            fogVFX.SetFloat("spawnRate", 0);

            asset.shadowDistance = orinigalShadowDistance;
        }
        else if (this.weatherState == WeatherState.WhiteDay)
        {
            RenderSettings.skybox = whiteDay;
            SetSnowSpawnRate(2000);
            snowVFX.SetFloat("MinSize", 0.02f);
            snowVFX.SetFloat("TurbIntensity", 0.8f);
            snowVFX.SetFloat("Gravity", -1.5f);
            snowVFX.SetFloat("Drag", 1);
            snowVFX.SetFloat("MaxSize", 0.04f);
            audioSource.clip = SoundsManager.Instance.normalWind;
            sun.intensity = 1f;
            sun.bounceIntensity = 5f;
            sun.colorTemperature = 6000;

        }
        else if (this.weatherState == WeatherState.Snowing)
        {
            RenderSettings.skybox = whiteDay;
            SetSnowSpawnRate(6000);
            snowVFX.SetFloat("MinSize", 0.04f);
            snowVFX.SetFloat("TurbIntensity", 0.8f);
            snowVFX.SetFloat("Gravity", -1.5f);
            snowVFX.SetFloat("Drag", 1);
            snowVFX.SetFloat("MaxSize", 0.08f);
            audioSource.clip = SoundsManager.Instance.snowWind;
            sun.intensity = 1f;
            sun.bounceIntensity = 5f;
            sun.colorTemperature = 6000;
        }
        else if (this.weatherState == WeatherState.SnowStorm)
        {
            RenderSettings.skybox = whiteDay;
            SetSnowSpawnRate(10000);
            snowVFX.SetFloat("MinSize", 0.05f);
            snowVFX.SetFloat("TurbIntensity", 3f);
            snowVFX.SetFloat("Gravity", -10f);
            snowVFX.SetFloat("Drag", 2.5f);
            snowVFX.SetFloat("MaxSize", 0.1f);
            audioSource.clip = SoundsManager.Instance.snowStormWind;
            sun.intensity = 1f;
            sun.bounceIntensity = 2.5f;
            sun.colorTemperature = 6000;
        }
        audioSource.Play();
        fogVFX.Reinit();
    }
}
public enum WeatherState
{
    Clear = 0,
    Snowing = 1,
    SnowStorm = 2,
    WhiteDay = 3,
}