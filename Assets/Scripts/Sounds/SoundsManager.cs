using UnityEngine;
using UnityEngine.Audio;

public class SoundsManager : MonoBehaviour
{
    [Header("Fox Sounds")]
    public AudioClip foxSnowStep;// Same as player (modified) ???
    public AudioClip foxRockStep;// Same as player (modified) ???
    public AudioClip foxHitSound;//-> player hit
    public AudioClip foxRunSqueak;//Squeaky Toy 3 ???
    [Header("Environement Sounds")]
    public AudioClip treeFall;//Tree Falling 1
    public AudioClip fireBurning;//Fire Crackle 1
    public AudioClip fireWoosh;//Fire Whoosh 1
    //Wind Spell 1 / Wind Spell 3 (for wind)
    [Header("Player Sounds")]
    public AudioClip playerPlaceLog;//Shield Block 3 (for place smth in general ???)
    public AudioClip playerSnowStep;//Footsteps in Snow 2
    public AudioClip playerRockStep;//Footsteps on Gravel 2 or Footsteps on Gravel 3
    public AudioClip playerAxeSwing;//Axe Blow 1
    public AudioClip playerCanDrink;//Drinking Gulps 1 (for drinking in general)
    public AudioClip playerCanThrow;//Armor Hit 3 (if metalic sound)
    public AudioClip playerSteakEat;//Eating Crunch 2 (for eating in general)
    public AudioClip playerGrab;//Soft Tap 2 ??? or same as playerPlaceLog ???
    public AudioClip playerDrop;//Item Drop 2 or Item Drop 3
    public AudioClip playerButtonSelect;//???
    public AudioClip playerInventoryItemGrab;//same as button click (or Soft Tap 1)
    public AudioClip playerInventoryItemDrop;//Soft Tap 2
    //Critical Hit 3 (for player hits)
    //[Header("UISounds")]
    //Button Click 2 (for button click)
    //Hover Blip 3 (for button hover)
    //
    [Header("Miscallenous")]
    public static SoundsManager Instance;
    
    void Awake() // attempt at a "singleton" but MUST BE SET IN THE SCRIPT ORDERING AT FIRST IN UNITY SETTINGS BECAUSE THIS IS BEING CALLED IN SOME ONENABLE() SCRIPTS
    {
        if (Instance != null && Instance != this) //avoid multiple instances
        {
            Destroy(gameObject);
            return;
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
 