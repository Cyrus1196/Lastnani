using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Health")]
    public int maxHealth = 100;
    private int currentHealth;
    public PlayerUI ui;
    public GameOverUI gameOverUI;

    [Header("Combat - Melee")]
    public int attackDamage = 1;
    public float attackRange = 1.3f;
    public LayerMask enemyLayer;
    public float attackCooldown = 0.25f;

    [Header("Combat - Gun")]
    public bool hasGun = false;
    public int killsToUnlockGun = 8;
    public float gunRange = 6f;
    public int gunDamage = 2;
    public GameObject gunVisual;
    public AudioClip gunShotClip;
    public float gunCooldown = 0.3f;

    // ⭐ ADDED BULLET SYSTEM
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletForce = 20f;

    [Header("Ammo System")]
    public int maxAmmo = 30;
    public int magazineSize = 5;
    private int currentAmmo = 0;
    private int currentMagazine = 0;

    [Header("Progression")]
    [SerializeField] private int zombieKillCount = 0;
    public int ZombieKillCount => zombieKillCount;

    [Header("Audio")]
    public AudioSource audioSource;

    public AudioClip walkClip;
    public AudioClip batAttackClip;
    public AudioClip crowbarAttackClip;
    public AudioClip gunAttackClip;

    private Rigidbody2D rb;
    private Animator anim;

    private float moveX, moveY;
    private bool isAttacking, isDead;

    private const int BAT = 1;
    private const int CROWBAR = 2;
    private const int GUN = 3;

    private int selectedWeapon;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        currentHealth = maxHealth;

        if (ui)
            ui.SetMaxHealth(maxHealth);

        if (gunVisual)
            gunVisual.SetActive(false);

        string weapon = PlayerPrefs.GetString("SelectedWeapon", "Bat");

        if (weapon == "Bat")
            selectedWeapon = BAT;
        else if (weapon == "Crowbar")
            selectedWeapon = CROWBAR;
    }

    void Update()
    {
        if (isDead) return;

        moveX = Input.GetAxisRaw("Horizontal");
        moveY = Input.GetAxisRaw("Vertical");

        float speed = Mathf.Abs(moveX) + Mathf.Abs(moveY);

        anim.SetFloat("Speed", speed);

        if (speed > 0.1f && !audioSource.isPlaying && walkClip != null)
        {
            audioSource.clip = walkClip;
            audioSource.loop = true;
            audioSource.Play();
        }
        else if (speed <= 0.1f && audioSource.clip == walkClip)
        {
            audioSource.Stop();
        }

        if (moveX != 0)
            transform.localScale = new Vector3(Mathf.Sign(moveX), 1f, 1f);

        if (Input.GetKeyDown(KeyCode.J))
        {
            StartAttack(selectedWeapon);
        }

        if (hasGun && Input.GetKeyDown(KeyCode.L))
        {
            if (currentMagazine > 0)
                StartAttack(GUN);
            else if (currentAmmo > 0)
                Reload();
            else
                Debug.Log("Out of ammo!");
        }

        if (hasGun && Input.GetKeyDown(KeyCode.R))
            Reload();
    }

    void FixedUpdate()
    {
        if (isDead || isAttacking) return;

        rb.linearVelocity = new Vector2(moveX, moveY).normalized * moveSpeed;
    }

    void StartAttack(int attackType)
    {
        if (isAttacking) return;

        if (audioSource.clip == walkClip)
            audioSource.Stop();

        isAttacking = true;

        anim.SetInteger("AttackType", attackType);
        anim.SetTrigger("Attack");

        float cooldown = (attackType == GUN) ? gunCooldown : attackCooldown;

        Invoke(nameof(EndAttack), cooldown);
    }

    void EndAttack()
    {
        isAttacking = false;
    }

    void Reload()
    {
        if (currentAmmo <= 0 || currentMagazine >= magazineSize)
        {
            Debug.Log("Cannot reload!");
            return;
        }

        int bulletsNeeded = magazineSize - currentMagazine;
        int bulletsToReload = Mathf.Min(bulletsNeeded, currentAmmo);

        currentMagazine += bulletsToReload;
        currentAmmo -= bulletsToReload;

        if (ui)
            ui.UpdateAmmo(currentMagazine, currentAmmo);
    }

    public void PlayOneShot()
    {
        if (!audioSource) return;

        if (selectedWeapon == BAT && batAttackClip)
            audioSource.PlayOneShot(batAttackClip);

        if (selectedWeapon == CROWBAR && crowbarAttackClip)
            audioSource.PlayOneShot(crowbarAttackClip);
    }

    public void DealDamageToEnemy()
    {
        Vector2 attackPos = (Vector2)transform.position + Vector2.right * transform.localScale.x;

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPos, attackRange, enemyLayer);

        foreach (Collider2D hit in hits)
        {
            IDamageable dmg = hit.GetComponent<IDamageable>();

            if (dmg != null && !dmg.IsDead)
                dmg.TakeDamage(attackDamage);
        }
    }

    // ⭐ UPDATED GUN SHOOT FUNCTION
    public void ShootGun()
{
    if (!hasGun)
        return;

    if (currentMagazine <= 0)
    {
        Debug.Log("Magazine empty!");
        return;
    }

    currentMagazine--;

    if (ui)
        ui.UpdateAmmo(currentMagazine, currentAmmo);

    if (bulletPrefab != null && firePoint != null)
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        Rigidbody2D bulletRB = bullet.GetComponent<Rigidbody2D>();

        if (bulletRB != null)
        {
            float direction = transform.localScale.x;
            bulletRB.linearVelocity = new Vector2(direction * bulletForce, 0f);
        }
    }

    if (audioSource && gunShotClip)
        audioSource.PlayOneShot(gunShotClip);
}

    public void RegisterZombieKill()
    {
        zombieKillCount++;

        if (ui)
            ui.AddZombieKill();
    }

    public void EnableGun()
    {
        hasGun = true;

        currentAmmo = maxAmmo - magazineSize;
        currentMagazine = magazineSize;

        if (gunVisual)
            gunVisual.SetActive(true);

        if (ui)
        {
            ui.ShowGunIcon();
            ui.UpdateAmmo(currentMagazine, currentAmmo);
        }
    }

    public void AddAmmo(int amount)
    {
        currentAmmo = Mathf.Min(currentAmmo + amount, maxAmmo);

        if (ui)
            ui.UpdateAmmo(currentMagazine, currentAmmo);
    }

    public void Heal(int amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);

        if (ui)
            ui.UpdateHealth(currentHealth);
    }

    public bool IsHealthFull()
    {
        return currentHealth >= maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (ui)
            ui.UpdateHealth(currentHealth);

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        isDead = true;

        rb.linearVelocity = Vector2.zero;

        if (gameOverUI)
            gameOverUI.ShowGameOver();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(transform.position, attackRange);

        if (hasGun)
        {
            Gizmos.color = Color.yellow;

            Gizmos.DrawLine(
                transform.position,
                transform.position + Vector3.right * transform.localScale.x * gunRange
            );
        }
    }
}