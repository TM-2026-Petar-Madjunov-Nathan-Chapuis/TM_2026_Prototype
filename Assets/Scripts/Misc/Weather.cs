using TM.Player;
using UnityEngine;

public class Weather : MonoBehaviour
{
    public WeatherState weatherState;
    public PlayerCamera playerCamera;
    [ColorUsage(true, true)]
    public Color weatherProbabilities; //r = clear, g = snowing, b = snowstorm, a  = whiteday

    public float weatherChangeTimer;
    public Material clear;
    public Material whiteDay;
    public ParticleSystem particleSystem;
    private float timer = 0f;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > weatherChangeTimer)
        {
            ChangeWeather();
            timer = 0f;
            Debug.Log("weather changed");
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
    private void ApplyWeather()
    {
        if (this.weatherState == WeatherState.Clear)
        {
            RenderSettings.skybox = clear;
        }
        else  
        {
            RenderSettings.skybox = whiteDay;
        }
    }
}
public enum WeatherState
{
    Clear = 0,
    Snowing = 1,
    SnowStorm = 2,
    WhiteDay = 3,
}