using System;
using UnityEngine;

public class TileGenerator : MonoBehaviour
{
    public Transform terrainParent;

    public GameObject TilePrefab;
    public bool AlternativeCombine = false;
    [Range(0.1f, 10f)]
    public float redistributionFactor = 1.5f;
    [Range(0.5f, 2f)]
    public float fudgeFactor = 1.2f;

#pragma warning disable UAC1009 // Unsupported collection type for serialization
    public int[][] resourceMap;
#pragma warning restore UAC1009 // Unsupported collection type for serialization
                               // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateTiles(AlternativeCombine);

        float a = 0f;
        a = FastDivideBy2(a);
        print(Convert.ToString(BitConverter.SingleToInt32Bits(a), 2));
        a = FastDivideBy2(a);
        print(Convert.ToString(BitConverter.SingleToInt32Bits(a), 2));
    }

    public void GenerateTiles(bool altWeights = false)
    {
        foreach (Transform child in terrainParent) Destroy(child.gameObject);

        int w = (int)transform.localScale.x;
        int h = (int)transform.localScale.z;
        var offset = GetOffset();

        //float[] weights = new float[noiseScales.Length];
        //weights[0] = 1f;
        //if (!altWeights) for(int i = 1; i < weights.Length; i++) weights[i] = weights[i - 1] * 0.5f;
        //else for (int i = 1; i < weights.Length; i++) weights[i] = weights[0] / i;
        //float weightSum = weights.Sum();

        var tX = transform.localPosition.x;
        var tY = transform.localPosition.z;

        float start = Time.realtimeSinceStartup;
        resourceMap = new int[h][];
        for (int y = 0; y < h; y++)
        {
            resourceMap[y] = new int[w];
            for (int x = 0; x < w; x++)
            {
                float sum = 0;

                //for (int i = 0; i < noiseScales.Length; i++)
                //{
                //    sum += Noise(x, y, noiseScales[i]) * weights[i];
                //}
                //sum /= weightSum;
                //sum = Mathf.Pow(sum * fudgeFactor, redistributionFactor);

                var resources = Resources.I.resources;
                var tResources = new float[resources.Length];
                for (int i = 0; i < resources.Length; i++){
                    var val = LayeredNoise(x + tX + resources[i].mapOffset, y + tY + resources[i].mapOffset, resources[i].mapScale, resources[i].mapLayers);
                    tResources[i] = val;
                    sum += val;
                }

                Resource resource = null;
                for (int i = 0; i < resources.Length; i++)
                {
                    var val = (sum - tResources[i]) / (tResources.Length - 1);
                    if (tResources[i] > val - resources[i].spawnBias) resource = resources[i];
                }

                Vector3 pos = new Vector3(offset.x + x, offset.y, offset.z + y);
                GameObject tile = Instantiate(TilePrefab, pos, Quaternion.identity);
                tile.transform.SetParent(terrainParent);

                if (resource != null) {
                    resourceMap[y][x] = resource.ID;
                    tile.transform.GetComponent<Renderer>().material.color = resource.mapColor;
                }
                else
                {
                    resourceMap[y][x] = -1;
                    tile.transform.GetComponent<Renderer>().material.color = Color.black;
                }
            }
        }
        print("Tile generation took: " + (Time.realtimeSinceStartup - start).ToString() + " seconds.");
    }

    private float LayeredNoise(float x, float y, float scale, int layers)
    {
        float sum = 0;
        x *= scale;
        y *= scale;

        for (int i = 0; i < layers; i++)
        {
            var ax = FastDivideBy2(x, i);
            var ay = FastDivideBy2(y, i);
            var noise = Mathf.PerlinNoise(ax, ay);
            sum += FastDivideBy2(Mathf.PerlinNoise(ax, ay), i);
        }
        return sum / layers * Mathf.Pow(1.5f, layers - 1);
    }
    //1 bit sign, 8 bit exponent, 23 bit fraction we only really care about exponent
    const int fExp = 0b11111111 << 23;                                      //Exponents of a float are these bits
    const int fExpS = 1 << 23;
    private float FastDivideBy2(float num, int pow = 1)
    {
        var x = BitConverter.SingleToInt32Bits(num);
        int exp = (x & fExp) - fExpS * pow;                                 //Extract exponent and add 1 to it
        x = (x & ~fExp) + exp;                                              //Add modified exponent back
        return BitConverter.Int32BitsToSingle(x);
    }
    //1 bit sign, 13 bit exponent, 52 bit fraction
    const long dExp = 0b11111111_11111 << 52;
    const long dExpS = 1 << 52;
    private double FastDivideBy2(double num, int pow = 1)
    {
        var x = BitConverter.DoubleToInt64Bits(num);
        long exp = (x & dExp) - dExpS * pow;                                //Extract exponent and add 1 to it
        x = (x & ~fExp) + exp;                                              //Add modified exponent back
        return BitConverter.Int64BitsToDouble(x);
    }

    Vector3 GetOffset()
    {
        int w = (int)transform.localScale.x;
        int h = (int)transform.localScale.z;
        return new Vector3(
            -w / 2 + 0.5f + transform.position.x,
            0,
            -h / 2 + 0.5f + transform.position.z
            );
    }

    public Vector2Int GridPosFromWorldPos(Vector3 worldPos)
    {
        var local = transform.InverseTransformPoint(worldPos);
        var gridPos = Vector2Int.FloorToInt(new ((local.x + 0.5f) * transform.localScale.x, (local.z + 0.5f) * transform.localScale.z));
        return gridPos;
    }

    //public Vector3 WorldPosFromGridPos(Vector2Int gridPos)
    //{
    //    return transform.TransformPoint(new Vector3(gridPos.x / transform.localScale.x, 0, gridPos.y / transform.localScale.z));
    //}
}
