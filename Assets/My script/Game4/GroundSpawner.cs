using UnityEngine;

public class GroundSpawner : MonoBehaviour
{
    [Header("Spawning")]
    [SerializeField] private GameObject[] groundPrefab;
    [SerializeField] private Vector2 spawnPos;

    // Start is called before the first frame update
    void Start()
    {
        for (int i=0; i<6; i++)
        {
            SpawnGround();
        }
    }

    public void SpawnGround()
     {
        int prefabIndex = Random.Range(0, groundPrefab.Length);
        GameObject tempGround = Instantiate(groundPrefab[prefabIndex], spawnPos, Quaternion.identity);
        spawnPos = tempGround.transform.GetChild(1).transform.position;
        }


}