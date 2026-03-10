using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BossSummoner : MonoBehaviour, IDamageable
{
    public Animator animator;
    public Transform player;

    [Header("Boss Health")]
    public int maxHealth = 300;
    [SerializeField] private int currentHealth;

    public bool IsDead { get; private set; }

    [Header("Activation")]
    public bool bossActivated;

    [Header("Projectile Settings")]
    public GameObject projectilePrefab;
    public Transform[] firePoints;
    public int projectileCount = 3;
    public float projectileSpeed = 8f;
    public float spread = 45f;

    [Header("Summon Settings")]
    public GameObject[] zombiePrefabs;
    public Transform[] spawnPoints;
    public int minSpawn = 2;
    public int maxSpawn = 5;

    [Header("Pattern Timing")]
    public float idleTime = 2f;

    [Header("Boss Pattern")]
    public List<BossAction> attackPattern = new List<BossAction>();

    // ── NEW: wire this in the Inspector OR let FindUI() locate it ──
    [Header("UI (optional – auto-found if blank)")]
    public PlayerUI playerUI;

    private int patternIndex = 0;

    public enum BossAction
    {
        Idle,
        SpreadAttack,
        SpiralAttack,
        BulletRain,
        Summon
    }

    void Start()
    {
        currentHealth = maxHealth;

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
                player = p.transform;
        }

        FindUI();

        StartCoroutine(BossLoop());
    }

    void FindUI()
    {
        if (playerUI != null) return;                          // already set in Inspector

        playerUI = FindFirstObjectByType<PlayerUI>();

        if (playerUI == null)
            Debug.LogError("BossSummoner: PlayerUI NOT FOUND in scene!");
    }

    // ── Called by BossTrigger ──────────────────────────────────────
    public void ActivateBoss()
    {
        bossActivated = true;

        // Make sure UI knows the max HP so the slider is set up correctly
        FindUI();
        if (playerUI != null)
        {
            playerUI.ShowBossHealth("Zombie Summoner", maxHealth);
            playerUI.UpdateBossHealth(currentHealth);
        }
    }

    IEnumerator BossLoop()
    {
        while (!IsDead)
        {
            if (!bossActivated)
            {
                yield return null;
                continue;
            }

            if (attackPattern == null || attackPattern.Count == 0)
            {
                yield return null;
                continue;
            }

            BossAction action = attackPattern[patternIndex];

            switch (action)
            {
                case BossAction.Idle:          yield return Idle();         break;
                case BossAction.SpreadAttack:  yield return SpreadAttack(); break;
                case BossAction.SpiralAttack:  yield return SpiralAttack(); break;
                case BossAction.BulletRain:    yield return BulletRain();   break;
                case BossAction.Summon:        yield return SummonWave();   break;
            }

            patternIndex++;
            if (patternIndex >= attackPattern.Count)
                patternIndex = 0;
        }
    }

    IEnumerator Idle()
    {
        if (animator != null) animator.Play("idle");
        yield return new WaitForSeconds(idleTime);
    }

    IEnumerator SpreadAttack()
    {
        if (animator != null) animator.SetTrigger("Attack");
        yield return new WaitForSeconds(0.4f);
        if (player == null) yield break;

        foreach (Transform firePoint in firePoints)
        {
            Vector2 baseDir = (player.position - firePoint.position).normalized;
            float startAngle = -spread * 0.5f;
            float step = spread / (projectileCount - 1);

            for (int i = 0; i < projectileCount; i++)
            {
                float angle = startAngle + step * i;
                Vector2 dir = Quaternion.Euler(0, 0, angle) * baseDir;
                SpawnProjectile(firePoint.position, dir);
            }
        }
        yield return new WaitForSeconds(1f);
    }

    IEnumerator SpiralAttack()
    {
        if (animator != null) animator.SetTrigger("Attack");

        for (int i = 0; i < 12; i++)
        {
            float angle = i * 30f;
            Vector2 dir = Quaternion.Euler(0, 0, angle) * Vector2.right;
            SpawnProjectile(transform.position, dir);
            yield return new WaitForSeconds(0.1f);
        }
    }

    IEnumerator BulletRain()
    {
        if (animator != null) animator.SetTrigger("Attack");
        if (player == null) yield break;

        for (int i = 0; i < 15; i++)
        {
            Vector2 spawnPos = player.position + new Vector3(Random.Range(-4f, 4f), 5f, 0);
            SpawnProjectile(spawnPos, Vector2.down);
            yield return new WaitForSeconds(0.15f);
        }
    }

    IEnumerator SummonWave()
    {
        if (animator != null) animator.SetTrigger("Summon");
        yield return new WaitForSeconds(0.6f);

        int spawnAmount = Random.Range(minSpawn, maxSpawn + 1);
        for (int i = 0; i < spawnAmount; i++)
        {
            GameObject zombie = zombiePrefabs[Random.Range(0, zombiePrefabs.Length)];
            Transform spawn  = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Instantiate(zombie, spawn.position, Quaternion.identity);
        }
        yield return new WaitForSeconds(1f);
    }

    void SpawnProjectile(Vector2 pos, Vector2 dir)
    {
        if (projectilePrefab == null) return;
        GameObject proj = Instantiate(projectilePrefab, pos, Quaternion.identity);
        Rigidbody2D rb  = proj.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = dir.normalized * projectileSpeed;
    }

    public void TakeDamage(int damage)
    {
        if (IsDead) return;

        currentHealth -= damage;
        currentHealth  = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log("Boss HP: " + currentHealth);

        // No FindUI() call needed every hit – playerUI is already cached
        if (playerUI != null)
            playerUI.UpdateBossHealth(currentHealth);

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        if (IsDead) return;
        IsDead = true;

        StopAllCoroutines();

        if (animator != null)
            animator.SetTrigger("Die");

        if (playerUI != null)
            playerUI.HideBossHealth();

        Destroy(gameObject, 2f);
    }
}