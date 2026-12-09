using UnityEngine;
using UnityEngine.UI;

public class EnemyState : MonoBehaviour
{
    [Header("Volador")]
    [SerializeField] private bool esVolador = false;
    [SerializeField] private float gravedadCaida = 3f;

    public int hp = 30;
    public Text texto;

    public bool EstaMuerto { get; private set; }
    public EnemyAnimation Animacion { get; private set; }

    private Rigidbody2D cuerpo;
    private bool cayendo;

    private void Awake()
    {
        Animacion = GetComponent<EnemyAnimation>();

        if (!Animacion && TryGetComponent<Animator>(out _))
            Animacion = gameObject.AddComponent<EnemyAnimation>();

        cuerpo = GetComponent<Rigidbody2D>();

        if (esVolador && cuerpo)
            cuerpo.gravityScale = 0f;
    }

    private void Start()
    {
        MostrarTexto();

        if (hp <= 0)
            Morir();
    }

    public void TakeHp(int dmg)
    {
        if (EstaMuerto || dmg <= 0) return;

        hp = Mathf.Max(0, hp - dmg);

        MostrarTexto();

        if (hp == 0)
            Morir();
        else
            Animacion?.Reproducir(EstadoEnemy.HIT);
    }

    public void MostrarTexto()
    {
        if (texto)
            texto.text = "Hp: " + hp;
    }

    private void Morir()
    {
        if (EstaMuerto) return;

        EstaMuerto = true;

        if (esVolador)
        {
            IniciarCaida();
            return;
        }

        if (cuerpo)
            cuerpo.simulated = false;

        Destroy(gameObject, Animacion?.Reproducir(EstadoEnemy.DIE) ?? 0f);
    }

    private void IniciarCaida()
    {
        if (!cuerpo)
        {
            Destroy(gameObject);
            return;
        }

        cayendo = true;

        cuerpo.gravityScale = gravedadCaida;
        cuerpo.linearVelocity = Vector2.zero;

        if (Animacion)
            Animacion.ReproducirAnimacion("Fall");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!cayendo) return;

        bool esSuelo =
            collision.gameObject.CompareTag("Block") ||
            collision.gameObject.layer == LayerMask.NameToLayer("Suelo");

        if (!esSuelo) return;

        cayendo = false;

        cuerpo.linearVelocity = Vector2.zero;
        cuerpo.simulated = false;

        float tiempo = Animacion?.Reproducir(EstadoEnemy.DIE) ?? 0f;

        Destroy(gameObject, tiempo);
    }
}