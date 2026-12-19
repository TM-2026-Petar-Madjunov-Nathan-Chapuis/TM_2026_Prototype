using System;
using Newtonsoft.Json;
using TM.Saving;
using UnityEngine;
namespace TM.Player
{
    public class PlayerInfo : HealthManager, ISaveable
    {

        public float playerHunger; // 100 -> 0
        public float playerThirst; // 100 -> 0


        public float playerNormalCorporalTemperature = 37f; //Constante 
        public float coldTemperatureLimit = 24f; //Constante // la vie est perdue 10* plus vite et mort
        public float hotTemperatureLimit = 43f; //Constante // la vie est perdue 10* plus vite et mort
        public float hypothermiaTemperature = 35f; //Constante // la vie est perdue 1* plus vite (=)
        public float hyperthermiaTemperature = 39f; //Constante // la vie est perdue 1* plus vite (=)

        public float playerCorporalTemperature; // [24; 43] < 28 mort, > 42 mort
        public float playerFeelAmbiantTemperature = 20f;
        public float playerThermalBlilan;
        public float playerClothesResistance = 0f; // 0 -> 1

        public float playerMetabolismWork; // -20 <-> 20 // (sans playerBaseMetabolismwork)
        public float playerBaseMaximumMetabolismwork = 20f; //Constante //ce que le metabolisme peut thermoréguler dans les meilleurs conditions
        public float playerMinimumMetabolismWork = -20f;
        public float playerMaximumMetabolismWork = 20f;
        public float playerBaseMetabolismwork = 8f; //Constante //le metabolisme produit par le corp quoi qu'il arrive

        [SerializeField] private DeathScreenManager deathScreenManager;
        [SerializeField] private DamagesTakenHUD damagesTakenHUD;

        public string UID => "PlayerInfos";

        void Start()
        {
            //this.health = 100;
            TakeDamage(0,"Who knows"); // to see if the player isnt already dead
        }

        public override void TakeDamage(float ammount, string source)
        {
            this.health -= ammount;

            
            if (this.health <= 0)
            {
                this.Die(source);
            }
                
            else if(ammount > 5)//or use : source is not ("Hunger" or "Thirst" or "Hypothermia" or "Hyperthermia" or "Who knows")
            {
                if(this.health >= 50)
                {
                    damagesTakenHUD.DisplayDamagesTakenHUD(40, 0);
                }
                else // -infini to 49.9
                {
                    damagesTakenHUD.DisplayDamagesTakenHUD(40,  (int)(50f - this.health));
                }
            }
        }

        public override void RestoreHealth(float ammount)
        {
            Debug.Log("player restored health : " + ammount);
            this.health += ammount;
            this.health = Mathf.Clamp(this.health, 0, 100);
        }

        protected override void Die(string source)
        {
            Debug.Log("player died by " + source);
            this.gameObject.GetComponent<AudioSource>().PlayOneShot(SoundsManager.Instance.playerDeath);
            deathScreenManager.DisplayDeathScreen(source);
            this.health = 100;//for now just restore health
        }

        public object SaveData()
        {
            PlayerSaveData playerSaveData = new PlayerSaveData
            {
                playerHunger = this.playerHunger,
                playerThirst = this.playerThirst,
                playerCorporalTemperature = this.playerCorporalTemperature,
                playerMetabolismWork = this.playerMetabolismWork,
                playerHealth = this.health,
            };
            return playerSaveData;
        }

        public void LoadData(string data)
        {
            PlayerSaveData saveData = JsonConvert.DeserializeObject<PlayerSaveData>(data);
            this.playerHunger = saveData.playerHunger;
            this.playerThirst = saveData.playerThirst;
            this.playerMetabolismWork = saveData.playerMetabolismWork;
            this.playerCorporalTemperature = saveData.playerCorporalTemperature;
            this.health = saveData.playerHealth;
        }
    }
    [Serializable]
    public struct PlayerSaveData
    {
        public float playerHunger;
        public float playerThirst;
        public float playerCorporalTemperature;
        public float playerMetabolismWork;
        public float playerHealth;
    }
}
