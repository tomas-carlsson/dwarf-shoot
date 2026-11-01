
using System.Collections.Generic;
using UnityEngine;

public class ChunkManager : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private GameObject chunkPrefab;
    [SerializeField] private float chunkWidth = 10f;
    [SerializeField] private int renderDistance = 2;

    private readonly Dictionary<int, GameObject> chunks = new();

    private void Start()
    {
        UpdateChunks();
    }

    private void Update()
    {
        UpdateChunks();
    }

    private void UpdateChunks()
    {
        int currentChunk = Mathf.FloorToInt(player.position.x / chunkWidth);

        for (int i = currentChunk - renderDistance; i <= currentChunk + renderDistance; i++)
        {
            if (!chunks.ContainsKey(i))
            {
                Vector3 position = new Vector3(i * chunkWidth, chunkPrefab.transform.position.y, 0f);
                GameObject chunk = Instantiate(chunkPrefab, position, Quaternion.identity, transform);
                chunks.Add(i, chunk);
            }
        }
    }
}
