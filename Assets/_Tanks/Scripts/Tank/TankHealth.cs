using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TankHealth : MonoBehaviour
{
    public float m_StartingHealth = 100f;
    public Slider m_Slider;
    public Image m_FillImage;
    public Color m_FullHealthColor = Color.green;
    public Color m_ZeroHealthColor = Color.red;
    public GameObject m_ExplosionPrefab;

    private AudioSource m_ExplosionAudio;
    private ParticleSystem m_ExplosionParticles;
    private float m_CurrentHealth;
    private bool m_Dead;

    // --- POWER UPS ---
    public bool m_HasShield;
    public bool m_IsInvincible;

    private Coroutine m_ShieldCoroutine;
    private Coroutine m_InvincibleCoroutine;

    private void Awake()
    {
        m_ExplosionParticles =
            Instantiate(m_ExplosionPrefab).GetComponent<ParticleSystem>();

        m_ExplosionAudio =
            m_ExplosionParticles.GetComponent<AudioSource>();

        m_ExplosionParticles.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        m_CurrentHealth = m_StartingHealth;
        m_Dead = false;

        m_HasShield = false;
        m_IsInvincible = false;

        SetHealthUI();
    }

    public void TakeDamage(float amount)
    {
        // Si es invencible no recibe daño
        if (m_IsInvincible)
            return;

        // Si tiene escudo lo consume y no pierde vida
        if (m_HasShield)
        {
            m_HasShield = false;
            return;
        }

        m_CurrentHealth -= amount;

        SetHealthUI();

        if (m_CurrentHealth <= 0f && !m_Dead)
        {
            OnDeath();
        }
    }

    private void SetHealthUI()
    {
        m_Slider.value = m_CurrentHealth;

        m_FillImage.color = Color.Lerp(
            m_ZeroHealthColor,
            m_FullHealthColor,
            m_CurrentHealth / m_StartingHealth
        );
    }

    private void OnDeath()
    {
        m_Dead = true;

        m_ExplosionParticles.transform.position = transform.position;
        m_ExplosionParticles.gameObject.SetActive(true);

        m_ExplosionParticles.Play();
        m_ExplosionAudio.Play();

        gameObject.SetActive(false);
    }

    // =========================
    // POWER UPS
    // =========================

    // Escudo por duración
    public void ToggleShield(float duration)
    {
        if (m_ShieldCoroutine != null)
            StopCoroutine(m_ShieldCoroutine);

        m_ShieldCoroutine = StartCoroutine(ShieldRoutine(duration));
    }

    private IEnumerator ShieldRoutine(float duration)
    {
        m_HasShield = true;

        yield return new WaitForSeconds(duration);

        m_HasShield = false;
    }

    // Invencibilidad por duración
    public void ToggleInvincibility(float duration)
    {
        if (m_InvincibleCoroutine != null)
            StopCoroutine(m_InvincibleCoroutine);

        m_InvincibleCoroutine = StartCoroutine(InvincibleRoutine(duration));
    }

    private IEnumerator InvincibleRoutine(float duration)
    {
        m_IsInvincible = true;

        yield return new WaitForSeconds(duration);

        m_IsInvincible = false;
    }
    public void ToggleInvincibility()
{
    m_IsInvincible = !m_IsInvincible;
}

    // Curación
    public void IncreaseHealth(float amount)
    {
        m_CurrentHealth += amount;

        if (m_CurrentHealth > m_StartingHealth)
            m_CurrentHealth = m_StartingHealth;

        SetHealthUI();
    }
}
