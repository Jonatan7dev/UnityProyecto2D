using UnityEngine;

[RequireComponent(typeof(EnemyState), typeof(Rigidbody2D), typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class MimicAttack : MonoBehaviour
{
    [Header("Interacción con E")]
    [Min(0.01f)] public float radioInteraccion = 1.5f;

    [Header("Persecución y mordisco")]
    [Min(0f)] public float velocidad = 2.5f;
    [Min(0.01f)] public float alcanceMordisco = 1.2f;
    [Min(0.1f)] public float segundosEntreAtaques = 1.5f;
    [Min(1)] public int dano = 10;

    [Header("Objeto que deja al morir")]
    public GameObject [] powerUp;
    public Transform puntoDrop;

    private EnemyState vida;
    private PlayerState jugador;
    private Rigidbody2D cuerpo;
    private SpriteRenderer sprite;
    private bool despierto;
    private bool itemSoltado;
    private float siguienteAtaque;
    private float finMordisco;

    private void Awake()
    {
        vida = GetComponent<EnemyState>();
        cuerpo = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        GameObject objetoJugador = GameObject.FindGameObjectWithTag("Player");
        if (objetoJugador) jugador = objetoJugador.GetComponent<PlayerState>();
    }

    private void Update()
    {
        if (despierto || vida.EstaMuerto || !jugador || jugador.EstaMuerto || Time.timeScale == 0f)
            return;

        if (Input.GetKeyDown(KeyCode.E) && DistanciaAlJugador() <= radioInteraccion)
        {
            despierto = true;
            MirarAlJugador();
            Morder();
        }
    }

    private void FixedUpdate()
    {
        if (vida.EstaMuerto) return;
        if (!despierto)
        {
            vida.Animacion.Mover(false);
            return;
        }

        if (!jugador || jugador.EstaMuerto)
        {
            cuerpo.linearVelocityX = 0f;
            vida.Animacion.Mover(false);
            return;
        }

        if (Time.time < finMordisco) return;

        MirarAlJugador();
        if (DistanciaAlJugador() <= alcanceMordisco)
        {
            cuerpo.linearVelocityX = 0f;
            if (Time.time >= siguienteAtaque) Morder();
            else vida.Animacion.Mover(false);
            return;
        }

        float desplazamiento = jugador.transform.position.x - cuerpo.position.x;
        cuerpo.linearVelocityX = Mathf.Clamp(desplazamiento / Time.fixedDeltaTime, -velocidad, velocidad);
        vida.Animacion.Mover(Mathf.Abs(cuerpo.linearVelocityX) > 0.01f);
    }

    private float DistanciaAlJugador()
    {
        return Vector2.Distance(cuerpo.position, jugador.transform.position);
    }

    private void MirarAlJugador()
    {
        float diferencia = jugador.transform.position.x - cuerpo.position.x;
        if (Mathf.Abs(diferencia) > 0.01f) sprite.flipX = diferencia < 0f;
    }

    private void Morder()
    {
        cuerpo.linearVelocityX = 0f;
        float duracion = vida.Animacion.Reproducir(EstadoEnemy.ATTACK);
        // EnemyAnimation devuelve cero si todavía se está reproduciendo Hit.
        if (duracion <= 0f) return;

        finMordisco = Time.time + duracion;
        siguienteAtaque = Time.time + Mathf.Max(duracion, segundosEntreAtaques);
        if (DistanciaAlJugador() <= alcanceMordisco)
            jugador.RecibirDanoEnemigo(dano);
    }

    private void LateUpdate()
    {
        // EnemyState marca la muerte antes de que termine el clip Death.
        if (!vida.EstaMuerto || itemSoltado) return;
        itemSoltado = true;
        SpawnPowerUp();
    }

    private void SpawnPowerUp()
    {
        if (powerUp.Length == 0)
        {
            Debug.LogWarning("No hay Power-Ups asignados al cofre.");
            return;
        }

        int randomIndex = Random.Range(0, powerUp.Length);

        Instantiate(
            powerUp[randomIndex],
            puntoDrop.position,
            Quaternion.identity
        );
    }
}
