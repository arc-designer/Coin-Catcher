using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour
{
    [Header("Camera & Padding")]
    [SerializeField] Camera cam;          // assign Main Camera in Inspector
    [SerializeField] float edgePadding = 0.5f; // keep spawns away from the edges

    [Header("Prefabs")]
    [SerializeField] GameObject coinPrefab;
    [SerializeField] GameObject bombPrefab;

    [Header("Timing")]
    [SerializeField] float spawnInterval = 0.8f;
    [SerializeField] float minInterval = 0.35f;

    [Header("Chances")]
    [Range(0f,1f)] public float bombChance = 0.15f;

    [Header("Fall Speed")]
    [SerializeField] float minSpeed = 3.5f;
    [SerializeField] float maxSpeed = 6.5f;

    bool running;

    void Start()
    {
        if (!cam) cam = Camera.main;
        Begin();
    }

    public void Begin()
    {
        running = true;
        StartCoroutine(Loop());
    }

    IEnumerator Loop()
    {
        yield return new WaitForSeconds(0.5f);
        while (running)
        {
            SpawnOne();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnOne()
    {
        // Compute current visible bounds
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;

        float left  = cam.transform.position.x - halfW + edgePadding;
        float right = cam.transform.position.x + halfW - edgePadding;
        float topY  = cam.transform.position.y + halfH + 0.5f;   // spawn slightly above top

        float x = Random.Range(left, right);
        bool spawnBomb = Random.value < bombChance;
        GameObject prefab = spawnBomb ? bombPrefab : coinPrefab;

        GameObject go = Instantiate(prefab, new Vector3(x, topY, 0f), Quaternion.identity);

        var fall = go.AddComponent<Falling>();
        float killY = cam.transform.position.y - halfH - 0.5f;   // below bottom
        fall.Init(Random.Range(minSpeed, maxSpeed), killY);
    }

    public void RampUp()
    {
        spawnInterval = Mathf.Max(minInterval, spawnInterval - 0.08f);
        bombChance = Mathf.Clamp01(bombChance + 0.02f);
        minSpeed += 0.2f; maxSpeed += 0.2f;
    }
}
