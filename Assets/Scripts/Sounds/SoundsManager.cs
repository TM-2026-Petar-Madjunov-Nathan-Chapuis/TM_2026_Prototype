using UnityEngine;
using UnityEngine.Audio;

public class SoundsManager : MonoBehaviour
{
    [Header("Footstep")]
    public AudioClip SnowStep1;
    public AudioClip SnowStep2;
    public AudioClip SnowStep3;
    public AudioClip SnowStep4;
    public AudioClip RockStep1;
    public AudioClip RockStep2;
    public AudioClip RockStep3;
    public AudioClip RockStep4;
    [Header("Fox Sounds")]
    public AudioClip bearAggroSound;//-> player hit
    [Header("Fox Sounds")]
    public AudioClip foxHitSound;//-> player hit
    public AudioClip foxRunSqueak;//Squeaky Toy 3 ???
    [Header("Ambience Sounds")]
    public AudioClip normalWind;
    public AudioClip snowWind;
    public AudioClip snowStormWind;
    [Header("Environement Sounds")]
    public AudioClip treeFall;//Tree Falling 1
    public AudioClip fireBurning;//Fire Crackle 1
    public AudioClip fireWoosh;//Fire Whoosh 1
    public AudioClip wind1;
    public AudioClip wind2;
    //Wind Spell 1 / Wind Spell 3 (for wind)
    [Header("Player Sounds")]
    public AudioClip playerHit1;
    public AudioClip playerHit2;
    public AudioClip playerDeath;
    public AudioClip playerPlaceLog;//Shield Block 3 (for place smth in general ???)
    public AudioClip playerSnowStep;//Footsteps in Snow 2
    public AudioClip playerRockStep;//Footsteps on Gravel 2 or Footsteps on Gravel 3
    public AudioClip playerAxeSwing;
    public AudioClip playerAxeHit;//Axe Blow 1
    public AudioClip playerCanDrink;//Drinking Gulps 1 (for drinking in general)
    public AudioClip playerCanThrow;//Armor Hit 3 (if metalic sound)
    public AudioClip playerSteakEat;//Eating Crunch 2 (for eating in general)
    public AudioClip playerGrab;//Soft Tap 2 ??? or same as playerPlaceLog ???
    //Critical Hit 3 (for player hits)
    [Header("UISounds")]
    public AudioClip playerButtonClick;    //Button Click 2 (for button click)
    public AudioClip playerInventoryItemGrab;//same as button click (or Soft Tap 1)
    public AudioClip playerInventoryItemDrop;//Soft Tap 2
    public AudioClip playerButtonHover;    //Hover Blip 3 (for button hover)
    [Header("Miscallenous")]
    public static SoundsManager Instance;

    public AudioClip GravelFootstep()
    {
        switch (Random.Range(1, 5))
        {
            case 1: return RockStep1;
            case 2: return RockStep2;
            case 3: return RockStep3;
            default: return RockStep4;
        }
    }

    public AudioClip SnowFootstep()
    {
        switch (Random.Range(1, 5))
        {
            case 1: return SnowStep1;
            case 2: return SnowStep2;
            case 3: return SnowStep3;
            default: return SnowStep4;
        }
    }

    void Awake() // attempt at a "singleton" but MUST BE SET IN THE SCRIPT ORDERING AT FIRST IN UNITY SETTINGS BECAUSE THIS IS BEING CALLED IN SOME ONENABLE() SCRIPTS
    {
        if (Instance != null && Instance != this) //avoid multiple instances
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); //must persist through scenes.
    }
}
