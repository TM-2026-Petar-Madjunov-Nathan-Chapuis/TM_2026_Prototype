using JetBrains.Annotations;
using Newtonsoft.Json;
using TM.Inventory;
using TM.Player;
using TM.Saving;
using Unity.VisualScripting;
using UnityEngine;

public class Campfire : MonoBehaviour, IInteractable, ISaveable, IHeatObject
{
    [SerializeField] private float campfireHeat;
    [SerializeField] private MeshFilter meshFilter;
    [SerializeField] private Mesh onelog;
    [SerializeField] private Mesh twologs;
    [SerializeField] private Mesh threelogs;
    [SerializeField] private Mesh fourlogs;
    [SerializeField] private ParticleSystem fireParticles;
    [SerializeField] private GameObject meatPrefab;
    [SerializeField] private Transform transformParent;
    [SerializeField] private GameObject steakSocket;
    [SerializeField] private float throwStrength;
    public InteractionType GetInteractionType() => InteractionType.Fuel;
    private CampfireState campfireState = CampfireState.Empty;

    public string UID => "Campfire";

    public float? temp => GetTemperature();

    GameObject IHeatObject.gameObject => this.gameObject;

    private float GetTemperature()
    {
        if (this.campfireState == CampfireState.Lit)
        {
            return campfireHeat;
        }
        return 0;
    }

    public void Interact(GameObject player)
    {
        playerItemController playerItemController = player.GetComponent<playerItemController>();
        if (playerItemController.heldItemGameobject?.GetComponent<HeldItem>().itemData.GetItemType() == ItemType.Combustible)//clearly UGLY
        {
            player.GetComponent<InventoryManager>().DestroyItem(playerItemController.heldItem);
            player.GetComponent<AudioSource>().PlayOneShot(SoundsManager.Instance.playerPlaceLog);
            GameObject.Destroy(playerItemController.heldItemGameobject);
            this.IncrementFire();
        }
        if (playerItemController.heldItemGameobject?.GetComponent<HeldItem>().itemData.GetItemType() == ItemType.RawMeat)
        {
            if (this.campfireState == CampfireState.Lit)
            {
                GameObject meat = GameObject.Instantiate(meatPrefab, transformParent);
                meat.transform.position = steakSocket.transform.position;
                meat.GetComponent<Rigidbody>().AddForce(transform.up * throwStrength);
                player.GetComponent<InventoryManager>().DestroyItem(playerItemController.heldItem);
                GameObject.Destroy(playerItemController.heldItemGameobject);
            }
        }
    }
    private void IncrementFire()
    {
        if (this.campfireState == CampfireState.Empty)
        {
            this.campfireState = CampfireState.OneLog;
            this.meshFilter.mesh = onelog;
        }
        else if (this.campfireState == CampfireState.OneLog)
        {
            this.campfireState = CampfireState.TwoLogs;
            this.meshFilter.mesh = twologs;
        }
        else if (this.campfireState == CampfireState.TwoLogs)
        {
            this.campfireState = CampfireState.ThreeLogs;
            this.meshFilter.mesh = threelogs;
        }
        else if (this.campfireState == CampfireState.ThreeLogs)
        {
            this.campfireState = CampfireState.Lit;
            var emmision = this.fireParticles.emission;
            emmision.enabled = true;
            this.meshFilter.mesh = fourlogs;
            this.GetComponent<AudioSource>().Play();
        }
        else if (this.campfireState == CampfireState.Lit)
        {
            this.EmitBurst();
        }
    }

    private void EmitBurst()
    {
        for (int particleIndex = 0; particleIndex < 36; particleIndex++)
        {
            ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams
            {
                position = new Vector3(
                    Random.Range(-0.6f, 0.6f),
                    Random.Range(0f, 0.25f),
                    Random.Range(-0.6f, 0.6f)),
                velocity = (Random.insideUnitSphere + Vector3.up * 1.5f).normalized * Random.Range(8f, 10f), //random upwards direction and velocity
                startLifetime = Random.Range(0.4f, 0.9f),
                startSize = Random.Range(1f, 1.5f)
            };

            this.fireParticles.Emit(emitParams, 1);
        }
        this.GetComponent<AudioSource>().PlayOneShot(SoundsManager.Instance.fireWoosh);
    }
    void Start()
    {
        this.GetComponent<AudioSource>().clip = SoundsManager.Instance.fireBurning;
        this.meshFilter.mesh = null;
        var emission = this.fireParticles.emission;
        emission.enabled = false;
    }

    public object SaveData()
    {
        CampfireSaveData data = new CampfireSaveData { campfireStateIndex = (int)this.campfireState };
        return data;
    }

    public void LoadData(string data)
    {
        CampfireSaveData saveData = JsonConvert.DeserializeObject<CampfireSaveData>(data);
        this.campfireState = (CampfireState)saveData.campfireStateIndex;
        this.ApplyCampfireState();
    }

    private void ApplyCampfireState()
    {
        this.meshFilter.mesh = this.campfireState switch //selects right mesh based on the saved state.
        {
            CampfireState.Empty => null,
            CampfireState.OneLog => this.onelog,
            CampfireState.TwoLogs => this.twologs,
            CampfireState.ThreeLogs => this.threelogs,
            CampfireState.FourLogs => this.fourlogs, //right now this isnt used because four logs are gettting lit immediately.
            CampfireState.Lit => this.fourlogs,
        };

        var emission = this.fireParticles.emission;
        emission.enabled = this.campfireState == CampfireState.Lit; //light the fire if its lit.
        if (this.campfireState == CampfireState.Lit) this.GetComponent<AudioSource>().Play();
    }
}
public enum CampfireState
{
    Empty,
    OneLog,
    TwoLogs,
    ThreeLogs,
    FourLogs,
    Lit,
}
[System.Serializable]
public struct CampfireSaveData
{
    public int campfireStateIndex;
}