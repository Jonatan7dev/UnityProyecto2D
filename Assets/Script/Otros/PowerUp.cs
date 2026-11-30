using UnityEngine;

public class PowerUp : MonoBehaviour
{
    [Header("Power Up Type")]
    public bool healing;
    public bool strength;
    public bool shield;

    [Header("Power Up Values")]
    public int healingAmount = 25;
    public float strengthAmount = 10f;
    public float shieldAmount = 10f;

    [Header("Floating")]
    [SerializeField] private float floatAmplitude = 0.2f;
    [SerializeField] private float floatSpeed = 2f;

    private Vector3 initialPosition;

    private void Start()
    {
        initialPosition = transform.position;
    }

    private void Update()
    {
        float desplazamiento = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = initialPosition + Vector3.up * desplazamiento;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        AplicarEfecto(other.gameObject);
        Destroy(gameObject);
    }

    private void AplicarEfecto(GameObject jugador)
    {
        if (healing)
        {
            if (jugador.TryGetComponent(out PlayerState vida))
                vida.Heal(healingAmount);
        }
        else if (strength)
        {
            if (jugador.TryGetComponent(out PlayerAttack ataque))
                ataque.AumentarDanoEspada(strengthAmount);
        }
        else if (shield)
        {
            if (jugador.TryGetComponent(out PlayerState estado))
                estado.ActivarEscudo(shieldAmount);
        }
    }
}
