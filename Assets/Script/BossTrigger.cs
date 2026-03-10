using UnityEngine;

public class BossTrigger : MonoBehaviour
{
    public BossSummoner boss;
    public PlayerUI playerUI;

    public string bossName = "Zombie Summoner";

    private bool triggered = false;

    void Start()
    {
        if (playerUI == null)
        {
            playerUI = FindFirstObjectByType<PlayerUI>();
            if (playerUI == null)
                Debug.LogWarning("BossTrigger: PlayerUI not found in scene!");
        }

        if (boss == null)
        {
            boss = FindFirstObjectByType<BossSummoner>();
            if (boss == null)
                Debug.LogWarning("BossTrigger: BossSummoner not found in scene!");
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;

        Debug.Log("Boss Trigger Activated");

        // ── Tell the boss to activate – it will call ShowBossHealth internally ──
        if (boss != null)
        {
            boss.ActivateBoss();
        }
        else
        {
            Debug.LogWarning("BossTrigger: Missing BossSummoner reference.");
        }
    }
}