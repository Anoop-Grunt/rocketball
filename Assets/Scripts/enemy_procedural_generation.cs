using UnityEngine;

public class enemy_procedural_generation : MonoBehaviour
{
    public GameObject enemyPrefab;
    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i <= 100; i++)
        {
            Instantiate(enemyPrefab, new Vector3(Random.Range(0, 1000), Random.Range(0, 1000), Random.Range(0, 1000)), Quaternion.Euler(new Vector3(Random.Range(0, 10), Random.Range(0, 10), Random.Range(0, 10))));
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
