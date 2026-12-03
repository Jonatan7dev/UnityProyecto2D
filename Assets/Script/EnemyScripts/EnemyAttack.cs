using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemyState))]
public class EnemyAttack : MonoBehaviour
{
    public int danoContacto = 20;
    public float SegundosPorDano = 5f;
    private EnemyState estado;
    private Coroutine rutinaAtaque;
    

    private void Awake() => estado = GetComponent<EnemyState>();

    private void OnCollisionEnter2D(Collision2D choque)
    {
        if (estado.EstaMuerto || !choque.gameObject.CompareTag("Player")) return;
        if (!choque.gameObject.TryGetComponent(out PlayerState jugador) || jugador.EstaMuerto) return;

        if(rutinaAtaque == null)
        {
            rutinaAtaque =  StartCoroutine(AtacarJugador(jugador));
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        if(rutinaAtaque != null)
        {
            StopCoroutine(rutinaAtaque);
            rutinaAtaque = null;
        }
    }


    private IEnumerator AtacarJugador(PlayerState jugador)
    {
        while(!estado.EstaMuerto && !jugador.EstaMuerto)
        {
            estado.Animacion?.Reproducir(EstadoEnemy.ATTACK);
            jugador.RecibirDanoEnemigo(danoContacto);

            yield return new WaitForSeconds(SegundosPorDano);
        }

        rutinaAtaque = null;
    }
}
