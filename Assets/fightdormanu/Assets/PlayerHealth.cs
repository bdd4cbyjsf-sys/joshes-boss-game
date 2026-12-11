using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 100;
    public int currentHealth = 100;

    [Header("Damage")]
    public float flashDuration = 2f;
    public float invulnerabilityTime = 0.12f;
    public string defaultDeathScene = "";

    private SpriteRenderer[] flashSprites;
    private Color[] flashColors;
    private float lastHitTime = -999f;
    private bool dead;

    private void Awake()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        currentHealth = Mathf.Clamp(currentHealth <= 0 ? maxHealth : currentHealth, 0, maxHealth);
    }

    public void TakeDamage(int amount, string deathScene = null)
    {
        if (dead) return;
        if (Time.time - lastHitTime < invulnerabilityTime) return;

        lastHitTime = Time.time;
        currentHealth = Mathf.Max(0, currentHealth - Mathf.Max(0, amount));
        StartCoroutine(FlashRed());

        if (currentHealth > 0) return;

        dead = true;
        string target = string.IsNullOrEmpty(deathScene) ? defaultDeathScene : deathScene;
        if (!string.IsNullOrEmpty(target))
            SceneManager.LoadScene(target);
    }

    public void Heal(int amount)
    {
        if (dead) return;
        currentHealth = Mathf.Clamp(currentHealth + Mathf.Max(0, amount), 0, maxHealth);
    }

    public void ResetHealth()
    {
        dead = false;
        currentHealth = maxHealth;
    }

    private IEnumerator FlashRed()
    {
        CacheFlashSprites();

        for (int i = 0; i < flashSprites.Length; i++)
        {
            if (flashSprites[i] == null) continue;
            Color color = flashSprites[i].color;
            flashSprites[i].color = new Color(1f, 0.18f, 0.2f, color.a);
        }

        yield return new WaitForSeconds(flashDuration);

        for (int i = 0; i < flashSprites.Length; i++)
        {
            if (flashSprites[i] == null) continue;
            flashSprites[i].color = flashColors[i];
        }
    }

    private void CacheFlashSprites()
    {
        if (flashSprites != null && flashSprites.Length > 0) return;

        flashSprites = GetComponentsInChildren<SpriteRenderer>(true);
        flashColors = new Color[flashSprites.Length];
        for (int i = 0; i < flashSprites.Length; i++)
            flashColors[i] = flashSprites[i].color;
    }
}
