
using UnityEngine;
using UnityEngine.UI;

public class BarraVida : MonoBehaviour
{
    [Header("Character")]
    [SerializeField] private PlayerState personaje;
    [SerializeField] private EnemyState enemigo;

    [Header("Health Bar")]
    [SerializeField] private Image ImageVida;

    private float vidaMax;

    private void Start()
    {
        if (personaje != null)
        {
            vidaMax = personaje.hp;
        }
        else if (enemigo != null)
        {
            vidaMax = enemigo.hp;
        }
        else
        {
            Debug.LogError("No se ha asignado ningún personaje o enemigo.", this);
        }
    }

    private void Update()
    {
        if (personaje != null)
        {
            ImageVida.fillAmount = (float)personaje.hp / vidaMax;
        }
        else if (enemigo != null)
        {
            ImageVida.fillAmount = (float)enemigo.hp / vidaMax;
        }
    }
}
