using UnityEngine;

public class ChestOrMimicSpawn : MonoBehaviour
{
    public GameObject[] Mobs;

    private void Start()
    {
        SpawnPoint();
    }

    private void SpawnPoint()
    {
        if (Mobs == null || Mobs.Length == 0)
        {
            Debug.LogWarning("Asigna los prefabs del cofre y del Mimic.", this);
            return;
        }

        int randomIndex = Random.Range(0, Mobs.Length);
        GameObject prefab = Mobs[randomIndex];

        if (prefab == null)
        {
            Debug.LogWarning("El elemento elegido está vacío en Mobs.", this);
            return;
        }

        Instantiate(prefab, transform.position, transform.rotation);
    }
}
