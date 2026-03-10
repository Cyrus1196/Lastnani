using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerUI : MonoBehaviour
{
[Header("Health")]
public Slider healthSlider;
public TextMeshProUGUI healthText;


[Header("Zombie Kill Counter")]
public TextMeshProUGUI zombieKillText;
private int zombieKilled = 0;

[Header("Gun & Ammo UI")]
public GameObject gunAmmoPanel;
public Image gunIconImage;
public Image[] ammoBulletIcons;
public TextMeshProUGUI ammoText;

[Header("Gun Animation")]
public Sprite[] gunIconSprites;
public float animationSpeed = 0.1f;

[Header("Ammo Icons")]
public Sprite ammoSprite;
public Sprite emptyAmmoSprite;

[Header("Pickup Feedback")]
public TextMeshProUGUI pickupText;
public float pickupTextDuration = 1.2f;

[Header("Boss Health UI")]
public GameObject bossHealthPanel;
public Slider bossHealthSlider;
public TextMeshProUGUI bossNameText;

private int currentSpriteIndex = 0;
private float animationTimer = 0f;

private float pickupTimer = 0f;

void Awake()
{
    DontDestroyOnLoad(gameObject);
}

void Start()
{
    if (gunAmmoPanel != null)
        gunAmmoPanel.SetActive(false);

    if (zombieKillText != null)
        zombieKillText.text = "Zombie Killed: 0";

    if (ammoText != null)
        ammoText.text = "0 / 0";

    if (pickupText != null)
        pickupText.gameObject.SetActive(false);

    if (bossHealthPanel != null)
        bossHealthPanel.SetActive(false);
}

void Update()
{
    HandleGunAnimation();
    HandlePickupText();
}

void HandleGunAnimation()
{
    if (gunAmmoPanel == null ||
        !gunAmmoPanel.activeSelf ||
        gunIconSprites == null ||
        gunIconSprites.Length <= 1 ||
        gunIconImage == null)
        return;

    animationTimer += Time.deltaTime;

    if (animationTimer >= animationSpeed)
    {
        animationTimer = 0f;

        currentSpriteIndex++;
        if (currentSpriteIndex >= gunIconSprites.Length)
            currentSpriteIndex = 0;

        gunIconImage.sprite = gunIconSprites[currentSpriteIndex];
    }
}

void HandlePickupText()
{
    if (pickupText == null || !pickupText.gameObject.activeSelf)
        return;

    pickupTimer += Time.deltaTime;

    if (pickupTimer >= pickupTextDuration)
        pickupText.gameObject.SetActive(false);
}

// PLAYER HEALTH

public void SetMaxHealth(int maxHealth)
{
    if (healthSlider != null)
    {
        healthSlider.minValue = 0;
        healthSlider.maxValue = maxHealth;
        healthSlider.value = maxHealth;
    }

    if (healthText != null)
        healthText.text = "HP: " + maxHealth;
}

public void UpdateHealth(int currentHealth)
{
    if (healthSlider != null)
        healthSlider.value = currentHealth;

    if (healthText != null)
        healthText.text = "HP: " + currentHealth;
}

// ZOMBIE KILLS

public void AddZombieKill()
{
    zombieKilled++;

    if (zombieKillText != null)
        zombieKillText.text = "Zombie Killed: " + zombieKilled;
}

public int GetZombieKilled()
{
    return zombieKilled;
}

// GUN UI

public void ShowGunIcon()
{
    if (gunAmmoPanel != null)
        gunAmmoPanel.SetActive(true);

    if (gunIconSprites != null && gunIconSprites.Length > 0 && gunIconImage != null)
    {
        currentSpriteIndex = 0;
        gunIconImage.sprite = gunIconSprites[0];
    }
}

public void HideGunIcon()
{
    if (gunAmmoPanel != null)
        gunAmmoPanel.SetActive(false);
}

public void UpdateAmmo(int currentMagazine, int reserveAmmo)
{
    if (ammoText != null)
        ammoText.text = currentMagazine + " / " + reserveAmmo;

    if (ammoBulletIcons == null)
        return;

    for (int i = 0; i < ammoBulletIcons.Length; i++)
    {
        if (ammoBulletIcons[i] == null)
            continue;

        if (i < currentMagazine)
        {
            ammoBulletIcons[i].sprite = ammoSprite;
            ammoBulletIcons[i].color = Color.white;
        }
        else
        {
            ammoBulletIcons[i].sprite = emptyAmmoSprite;
            ammoBulletIcons[i].color = Color.white;
        }
    }
}

// PICKUP TEXT

public void ShowPickupText(string message)
{
    if (pickupText == null) return;

    pickupText.text = message;
    pickupText.gameObject.SetActive(true);
    pickupTimer = 0f;
}

// BOSS HEALTH

public void ShowBossHealth(string bossName, int maxHP)
{
    if (bossHealthPanel == null) return;

    bossHealthPanel.SetActive(true);

    if (bossHealthSlider != null)
    {
        bossHealthSlider.minValue = 0;
        bossHealthSlider.maxValue = maxHP;
        bossHealthSlider.value = maxHP;
    }

    if (bossNameText != null)
        bossNameText.text = bossName;
}

public void UpdateBossHealth(int currentHP)
{
    if (bossHealthSlider != null)
        bossHealthSlider.value = currentHP;
}

public void HideBossHealth()
{
    if (bossHealthPanel != null)
        bossHealthPanel.SetActive(false);
}

}
