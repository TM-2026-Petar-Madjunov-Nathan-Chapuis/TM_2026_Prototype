using UnityEngine;

public class FoxHealth : HealthManager
{
    public GameObject foxDollPrefab;
    public Material foxMaterial;
    public float foxHurtWindow;
    private float? timer;
    public void OnDisable()
    {
        this.foxMaterial.SetColor("_BaseColor", new Color(1f, 1f, 1f));
    }

    public override void TakeDamage(float ammount, string source)
    {
        Debug.Log("Fox took damage : " + ammount + " by " + source + " they had " + this.health);
        this.GetComponent<AudioSource>().PlayOneShot(SoundsManager.Instance.foxRunSqueak);
        this.health -= ammount;
        this.timer = foxHurtWindow;
        this.foxMaterial.SetColor("_BaseColor", new Color(1f, 0.6f, 0.6f));
        if (this.health < 0)
        {
            this.Die(source);
        }
    }
    void Start()
    {
        this.foxMaterial.SetColor("_BaseColor", new Color(1f, 1f, 1f));
        this.health = 100; 
    }
    void Update()
    {
        if (this.timer >= 0) this.timer -= Time.deltaTime;
        else if (this.timer < 0)
        {
            this.timer = null;
            this.foxMaterial.SetColor("_BaseColor", new Color(1f, 1f, 1f));
        }
    }
    public override void RestoreHealth(float ammount) //will never be used
    {
        Debug.Log("Fox restored health : " + ammount);
        this.health += ammount;
        Mathf.Clamp(0, 100, health);
    }

    protected override void Die(string source)
    {
        Debug.Log("Fox died by " + source);
        GameObject doll = GameObject.Instantiate(foxDollPrefab, this.transform.parent);
        doll.transform.SetPositionAndRotation(this.transform.position, this.transform.rotation);
        doll.GetComponent<Rigidbody>().AddForceAtPosition(doll.transform.position + new Vector3(0, 0.1f, 0), this.transform.up * -1000);
        this.foxMaterial.SetColor("_BaseColor", new Color(1f, 1f, 1f));
        Destroy(this.gameObject);
    }
}