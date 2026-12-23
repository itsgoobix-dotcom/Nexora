using UnityEngine;

public static class BlockTextures
{
    public const int Tiles = 4; // grass top, grass side, dirt, stone
    private const int Size = 16;

    public static Texture2D CreateAtlas()
    {
        var atlas = new Texture2D(Size * Tiles, Size, TextureFormat.RGBA32, false);
        atlas.filterMode = FilterMode.Point;
        atlas.wrapMode = TextureWrapMode.Clamp;

        var random = new System.Random(7);
        var grass = new Color(0.34f, 0.66f, 0.27f);
        var dirt = new Color(0.50f, 0.33f, 0.20f);
        var stone = new Color(0.52f, 0.54f, 0.57f);

        for (int tile = 0; tile < Tiles; tile++)
        for (int x = 0; x < Size; x++)
        {
            int fringe = 11 + random.Next(3);
            for (int y = 0; y < Size; y++)
            {
                Color color = tile == 0 ? grass : tile == 3 ? stone : dirt;
                if (tile == 1 && y >= fringe) color = grass;

                float shade = 0.88f + (float)random.NextDouble() * 0.22f;
                atlas.SetPixel(tile * Size + x, y,
                    new Color(color.r * shade, color.g * shade, color.b * shade, 1f));
            }
        }

        atlas.Apply();
        return atlas;
    }
}
