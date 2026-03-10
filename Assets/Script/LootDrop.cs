using UnityEngine;

public class LootDrop : MonoBehaviour
{
    [Header("Loot Prefabs")]
    public GameObject ammo;
    public GameObject bandage;
    public GameObject medkit;

    [Header("Drop Chances (%)")]
    [Range(0,100)] public float nothingChance = 50f;
    [Range(0,100)] public float ammoChance = 30f;
    [Range(0,100)] public float bandageChance = 15f;
    [Range(0,100)] public float medkitChance = 5f;

    [Header("Drop Spread")]
    public float dropRadius = 0.5f;

    private PlayerController player;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");

        if (p != null)
            player = p.GetComponent<PlayerController>();
    }

    public void DropLoot()
    {
        if (player == null)
            return;

        GameObject itemToDrop = null;

        float roll = Random.Range(0f, 100f);

        float cumulative = 0f;

        // NOTHING
        cumulative += nothingChance;
        if (roll < cumulative)
            return;

        // AMMO (ONLY IF PLAYER HAS GUN)
        if (player.hasGun)
        {
            cumulative += ammoChance;
            if (roll < cumulative)
                itemToDrop = ammo;
        }

        // BANDAGE
        cumulative += bandageChance;
        if (roll < cumulative && itemToDrop == null)
            itemToDrop = bandage;

        // MEDKIT
        cumulative += medkitChance;
        if (roll < cumulative && itemToDrop == null)
            itemToDrop = medkit;

        if (itemToDrop != null)
        {
            Vector2 offset = Random.insideUnitCircle * dropRadius;

            Instantiate(
                itemToDrop,
                (Vector2)transform.position + offset,
                Quaternion.identity
            );
        }
    }
}