using UnityEngine;

public class WeaponData : MonoBehaviour
{
    public GameObject pickupPrefab;

    [Header("Assessor Visuals")]
    public Sprite weaponSpriteVariant;

    [Header("Weapon Animation")]
    public string shootTrigger;
    public string idleTrigger;
    public string sprintTrigger;

    [Header("HUD Visuals")]
    public Sprite weaponHUDIcon;
}
