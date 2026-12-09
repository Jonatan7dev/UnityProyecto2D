using UnityEngine;

public class Bloqueo : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerState player = GetComponent<PlayerState>();
        if(player != null)
        {
            if(player.tieneLlave)
            {
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("Necesitas una llave");
            }
        }
    }
}
