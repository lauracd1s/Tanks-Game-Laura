using UnityEngine;

public class ShellExplosion : MonoBehaviour
{
    public LayerMask m_TankMask; // Filtra a qué objetos afecta la explosión (Players)
    public ParticleSystem m_ExplosionParticles; // Partículas de la explosión
    public AudioSource m_ExplosionAudio; // Audio de la explosión
    public float m_MaxDamage = 100f; // Daño máximo en el centro
    public float m_ExplosionForce = 1000f; // Fuerza aplicada en el centro
    public float m_MaxLifeTime = 2f; // Tiempo de vida de la bomba
    public float m_ExplosionRadius = 5f; // Radio máximo de la explosión

    private void Start()
    {
        // Destruye la bomba después de su tiempo de vida
        Destroy(gameObject, m_MaxLifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Obtiene todos los colliders dentro del radio
        Collider[] colliders = Physics.OverlapSphere(
            transform.position,
            m_ExplosionRadius,
            m_TankMask
        );

        // Recorre los colliders encontrados
        for (int i = 0; i < colliders.Length; i++)
        {
            Rigidbody targetRigidbody = colliders[i].GetComponent<Rigidbody>();

            if (!targetRigidbody)
                continue;

            // Aplica fuerza de explosión
            targetRigidbody.AddExplosionForce(
                m_ExplosionForce,
                transform.position,
                m_ExplosionRadius
            );

            // Busca el script TankHealth
            TankHealth targetHealth =
                targetRigidbody.GetComponent<TankHealth>();

            if (!targetHealth)
                continue;

            // Calcula el daño según distancia
            float damage = CalculateDamage(targetRigidbody.position);

            // Aplica el daño
            targetHealth.TakeDamage(damage);
        }

        // Separa las partículas del objeto bomba
        m_ExplosionParticles.transform.parent = null;

        // Reproduce partículas
        m_ExplosionParticles.Play();

        // Reproduce sonido
        m_ExplosionAudio.Play();

        // Destruye partículas cuando terminan
        Destroy(
            m_ExplosionParticles.gameObject,
            m_ExplosionParticles.main.duration
        );

        // Destruye la bomba
        Destroy(gameObject);
    }

    private float CalculateDamage(Vector3 targetPosition)
    {
        // Vector desde la explosión al objetivo
        Vector3 explosionToTarget =
            targetPosition - transform.position;

        // Distancia al objetivo
        float explosionDistance =
            explosionToTarget.magnitude;

        // Proporción relativa al radio
        float relativeDistance =
            (m_ExplosionRadius - explosionDistance) / m_ExplosionRadius;

        // Daño proporcional
        float damage = relativeDistance * m_MaxDamage;

        // Asegura que nunca sea negativo
        damage = Mathf.Max(0f, damage);

        return damage;
    }
}
