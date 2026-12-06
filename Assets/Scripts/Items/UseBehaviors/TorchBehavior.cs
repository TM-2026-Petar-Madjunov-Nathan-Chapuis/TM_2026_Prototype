using TM.Items;
using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Behaviors/Torch")]
public class TorchBehavior : UseBehavior
{
    public string animationTrigger;
    public float litTimer;
    public override void Use(HeldItem heldItem, bool pressed)
    {
        if (!pressed) return;
        if (heldItem.itemData is ItemData)
        {
            if (heldItem.Animate(animationTrigger))
            {
                //can add sound here later if needed
            }
        }
        else
        {
            base.Use(heldItem, pressed);
        }
    }
    public override void Collision(Collider collider, HeldItem heldItem, GameObject player)
    {
        if (heldItem.itemData is ItemData)
        {
            if (collider.gameObject.TryGetComponent<Campfire>(out Campfire campfire))
            {
                if (heldItem.gameObject.TryGetComponent(out Torch torch))
                {
                    torch.Light(litTimer);
                }
            }
        }
    }
}