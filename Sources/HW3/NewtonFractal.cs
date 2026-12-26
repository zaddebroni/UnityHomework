using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

[BurstCompile]
public struct DrawFractalJob : IJobParallelFor
{
    public int Size;
    public int MaxIterations;
    [WriteOnly] public NativeArray<Color32> Pixels;

    public void Execute(int index)
    {
        double x = (index % Size) * 4.0 / Size - 2.4;
        double y = (index / Size) * 4.0 / Size - 1.6;

        Pixels[index] = GetColor(x, y);
    }

    Color32 GetColor(double x, double y)
    {
        for (int i = 0; i < MaxIterations; i++)
        {
            double r2 = x * x + y * y;
            if (r2 < 1e-20)
                break;

            double nextX = (2 * x + (x * x - y * y) / (r2 * r2)) / 3;
            double nextY = (2 * y - 2 * x * y / (r2 * r2)) / 3;

            double dx = nextX - x;
            double dy = nextY - y;
            double step = dx * dx + dy * dy;

            x = nextX;
            y = nextY;

            if (step < 1e-12)
            {
                float t = i - (float)math.log2(-math.log10(math.max(step, 1e-30)) / 12);
                float light = 1 - math.smoothstep(2f, 13f, t);

                if (x > 0)
                    return Shade(53, 82, 142, light);

                if (y > 0)
                    return Shade(147, 90, 43, light);

                return Shade(140, 27, 105, light);
            }
        }

        return new Color32(28, 29, 34, 255);
    }

    Color32 Shade(int r, int g, int b, float light)
    {
        byte red = (byte)(28 + (r - 28) * light);
        byte green = (byte)(29 + (g - 29) * light);
        byte blue = (byte)(34 + (b - 34) * light);

        return new Color32(red, green, blue, 255);
    }
}

public class NewtonFractal : MonoBehaviour
{
    Texture2D texture;
    Material material;

    [Min(1)] public int maxIterations = 60;

    void Start()
    {
        texture = new Texture2D(1024, 1024, TextureFormat.RGBA32, false);

        var computeJob = new DrawFractalJob()
        {
            Size = texture.width,
            MaxIterations = maxIterations,
            Pixels = texture.GetRawTextureData<Color32>()
        };

        computeJob.Schedule(texture.width * texture.height, 128).Complete();
        texture.Apply();

        material = GetComponent<Renderer>().material;
        material.mainTexture = texture;
    }

    void OnDestroy()
    {
        Destroy(material);
        Destroy(texture);
    }
}
