using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public sealed class VoxelChunk : MonoBehaviour
{
    private const int Width = 16;
    private const int Height = 8;
    private const byte Air = 0, Grass = 1, Dirt = 2, Stone = 3;

    public Material material;

    private readonly byte[,,] blocks = new byte[Width, Height, Width];

    private static readonly Vector3Int[] Directions =
    {
        new Vector3Int(0, 0, -1), new Vector3Int(0, 0, 1),
        new Vector3Int(1, 0, 0), new Vector3Int(-1, 0, 0),
        new Vector3Int(0, 1, 0), new Vector3Int(0, -1, 0)
    };

    // Four corners per face, clockwise as seen from outside.
    private static readonly Vector3[,] Corners =
    {
        { new Vector3(0,0,0), new Vector3(0,1,0), new Vector3(1,1,0), new Vector3(1,0,0) },
        { new Vector3(1,0,1), new Vector3(1,1,1), new Vector3(0,1,1), new Vector3(0,0,1) },
        { new Vector3(1,0,0), new Vector3(1,1,0), new Vector3(1,1,1), new Vector3(1,0,1) },
        { new Vector3(0,0,1), new Vector3(0,1,1), new Vector3(0,1,0), new Vector3(0,0,0) },
        { new Vector3(0,1,0), new Vector3(0,1,1), new Vector3(1,1,1), new Vector3(1,1,0) },
        { new Vector3(0,0,1), new Vector3(0,0,0), new Vector3(1,0,0), new Vector3(1,0,1) }
    };

    private void Start()
    {
        Generate();
        BuildMesh();

        var meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = material;
        meshRenderer.material.SetTexture("_BaseMap", BlockTextures.CreateAtlas());
    }

    private void Generate()
    {
        for (int x = 0; x < Width; x++)
        for (int z = 0; z < Width; z++)
        {
            int top = 2 + Mathf.FloorToInt(Mathf.PerlinNoise(x * 0.12f, z * 0.12f) * 5f);
            top = Mathf.Clamp(top, 2, Height - 1);

            for (int y = 0; y <= top; y++)
                blocks[x, y, z] = y == top ? Grass : y >= top - 2 ? Dirt : Stone;
        }
    }

    private bool IsSolid(Vector3Int p)
    {
        if (p.x < 0 || p.y < 0 || p.z < 0 || p.x >= Width || p.y >= Height || p.z >= Width)
            return false;
        return blocks[p.x, p.y, p.z] != Air;
    }

    private void BuildMesh()
    {
        var vertices = new List<Vector3>();
        var uvs = new List<Vector2>();
        var triangles = new List<int>();

        for (int x = 0; x < Width; x++)
        for (int y = 0; y < Height; y++)
        for (int z = 0; z < Width; z++)
        {
            byte block = blocks[x, y, z];
            if (block == Air) continue;
            var position = new Vector3Int(x, y, z);

            for (int face = 0; face < 6; face++)
            {
                // Faces hidden by a neighbouring block are skipped.
                if (IsSolid(position + Directions[face])) continue;

                int start = vertices.Count;
                for (int i = 0; i < 4; i++)
                    vertices.Add((Vector3)position + Corners[face, i]);

                int tile = TileFor(block, face);
                float left = (tile + 0.01f) / BlockTextures.Tiles;
                float right = (tile + 0.99f) / BlockTextures.Tiles;
                uvs.Add(new Vector2(left, 0));
                uvs.Add(new Vector2(left, 1));
                uvs.Add(new Vector2(right, 1));
                uvs.Add(new Vector2(right, 0));

                triangles.AddRange(new[] { start, start + 1, start + 2, start, start + 2, start + 3 });
            }
        }

        var mesh = new Mesh();
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    private static int TileFor(byte block, int face)
    {
        if (block == Stone) return 3;
        if (block == Dirt || face == 5) return 2;
        return face == 4 ? 0 : 1;
    }
}
