using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    public GameObject dirtBlock;

    public GameObject stoneBlock;

    public GameObject grassBlock;

    public int chunkSize = 32;

    public float noiseScale = 0.1f;

    public int terrainHeight = 10;

    private Vector2 noiseOffset;

    // Start is called before the first frame update
    void Start()
    {
        int seed = Random.Range(1, 1000);
        var prng = new System.Random(seed);
        noiseOffset = new Vector2(
            prng.Next(-100000, 100000),
            prng.Next(-100000, 100000)
        );

        GenerateTerrain();        
    }

    void GenerateTerrain()
    {
        int half = chunkSize / 2;

        for(int x = -half; x < half; x++)
        {
            for(int z = -half; z < half; z++)
            {
                // 1) On calcule les coordonnées pour le bruit
                float nx = (x + noiseOffset.x) * noiseScale;
                float nz = (z + noiseOffset.y) * noiseScale;

                // 2)
                float noise = Mathf.PerlinNoise(nx, nz);

                //
                int Height = Mathf.FloorToInt(noise * terrainHeight);

                //
                for(int y = 0; y <= Height; y++)
                {
                    Vector3 pos = new Vector3(x, y, z);
                    if (y < 4)
                    {
                        Instantiate(stoneBlock, pos, Quaternion.identity);
                    }
                    else if (y > 3 && y < Height)
                    {
                        Instantiate(dirtBlock, pos, Quaternion.identity);
                    }
                    else
                    {
                        Instantiate(grassBlock, pos, Quaternion.identity);
                    }


                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
