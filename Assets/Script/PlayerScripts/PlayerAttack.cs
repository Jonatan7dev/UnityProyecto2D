using UnityEngine;

[RequireComponent(typeof(PlayerMovement), typeof(PlayerState), typeof(Animator))]
public class PlayerAttack : MonoBehaviour
{
    [Header("Proyectil")]
    public GameObject balaPrefab;
    public float distanciaDisparo = 1f;

    private float DanoEspada = 10f;

    [Header("Espada")]
    public float disRayo = 10f;
    public LayerMask layersActive;

    private PlayerMovement movement;
    private PlayerState state;
    private Animator animator;

    private AudioController audioDisparo;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        state = GetComponent<PlayerState>();
        animator = GetComponent<Animator>();
        audioDisparo = GetComponent<AudioController>();
    }

    private void Update()
    {
        if (state.EstaMuerto) return;

        if (Input.GetMouseButtonDown(1)) DispararProyectil();
        if (Input.GetMouseButtonDown(0)) AtacarConEspada();
    }

    private void DispararProyectil()
    {
        if (balaPrefab == null)
        {
            Debug.LogWarning("No has asignado el prefab de la bala.");
            return;
        }

        Vector3 posicionBala = transform.position +
            Vector3.right * (distanciaDisparo * movement.DireccionX);

        GameObject nuevaBala = Instantiate(balaPrefab, posicionBala, Quaternion.identity);
        if (nuevaBala.TryGetComponent(out Bala bala))
            bala.EstablecerDireccion(movement.DireccionX);

        if (audioDisparo != null)
            audioDisparo.AudioDisparo();
    }

    
    /*public void DisparoRayo()
    {
        AtacarConEspada();
    }*/

    private void AtacarConEspada()
    {
        Vector2 direccion = new Vector2(movement.DireccionX, 0f);
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direccion, disRayo, layersActive);

        if (hit.collider == null)
        {
            Debug.Log("No golpeó nada");
        }
        else
        {
            Debug.Log("Golpeado: " + hit.collider.name);
            if (hit.collider.CompareTag("Block"))
                Debug.Log("Es un Block: " + hit.transform.name);
            else if (hit.collider.TryGetComponent(out EnemyState enemigo))
                enemigo.TakeHp(Mathf.RoundToInt(DanoEspada));
        }

        Debug.DrawRay(transform.position, direccion * disRayo, Color.green, 1f);
        animator.SetTrigger("IsAttacking");
    }

    public void AumentarDanoEspada(float porcentaje)
    {
        DanoEspada *= 1f + porcentaje / 100f;
    }

}
