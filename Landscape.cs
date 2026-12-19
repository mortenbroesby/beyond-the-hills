using Godot;
using System;
using static Godot.Mathf;

public partial class Valley
{
    readonly Random dice = new(391);
    Texture2D atlas = null!, yard = null!;
    static float Height(float x, float z) => .32f * Sin(.64f * x + .2f * z) + .15f * Cos(z * 1.3f) + .05f * z;
    static Vector3 Ground(float x, float z) => new(x, Height(x, z), z);
    static readonly Vector2[] Gates = { new(6, -2), new(5, 4) };
    readonly Node3D[] plots = new Node3D[2];
    readonly int[] stages = { -1, -1 };

    void Landscape()
    {
        yard = GD.Load<Texture2D>("res://ArtWork/Yard.png");
        atlas = GD.Load<Texture2D>("res://ArtWork/Nordic.png");
        var mesh = new PlaneMesh { Size = new(44, 42), SubdivideWidth = 175, SubdivideDepth = 167 };
        var arrays = mesh.GetMeshArrays();
        var vertices = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        for (int i = 0; i < vertices.Length; i++)
            vertices[i] = Ground(vertices[i].X, vertices[i].Z);
        arrays[(int)Mesh.ArrayType.Vertex] = vertices;
        var land = new ArrayMesh();
        land.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        meadowMaterial = new ShaderMaterial { Shader = GD.Load<Shader>("res://Meadow.gdshader") };
        meadowMaterial.SetShaderParameter("meadow", GD.Load<Texture2D>("res://ArtWork/Grass.png"));
        AddChild(new MeshInstance3D { Mesh = land, MaterialOverride = meadowMaterial });
        woodcutter = Building(0, -7, -.45f, 4.35f);
        mill = Building(1, 0, .60f, 4.7f);
        CreateSpray();
        for (int i = 0; i < 2; i++)
        {
            plots[i] = new Node3D { Name = $"Bakery{i + 1}", Position = Ground(Gates[i].X + .75f, Gates[i].Y - .75f) };
            AddChild(plots[i]);
            Shadow(plots[i], 1.45f);
        }
        for (int i = 0; i < 250; i++)
        {
            float x = dice.NextSingle() * 33 - 16.5f, z = dice.NextSingle() * 29 - 15;
            if (Abs(x) < 10 && z > -8 && z < 9) continue;
            if (Abs(x + 2) < 1.6f && z < 0) continue;
            int tree = dice.Next(4, 6);
            float size = 2 + dice.NextSingle() * 2.2f;
            // Keep the first gate legible behind the near bank of trees.
            if (x + z > 4 && x + z < 15 && Abs(x - z - 8) < 3) continue;
            Building(tree, x, z, size);
        }
        foreach (var (x, z) in new (float, float)[] { (-9, 2), (-5, -4), (2, -5), (11, -1), (-6, 7), (-1, 8), (2, 8), (-4, 3.8f) })
            Building(dice.Next(4, 6), x, z, 2.7f);
        Building(8, -5.3f, -.55f, 1.3f);
        Building(8, 2.1f, -1.1f, 1.37f);
        for (float z = -9; z < -.5f; z += .44f)
        {
            float centre = -1.85f - Sin(z * .7f) * .55f;
            Building(9, centre - .86f, z, .48f + dice.NextSingle() * .45f);
            Building(9, centre + .86f, z, .5f + dice.NextSingle() * .48f);
        }
        foreach (var (x, z) in new (float, float)[] { (-7, 3), (-7.6f, 3.3f), (2.3f, 4), (-4, -2), (7, 1), (8, 1.3f), (-2, 6) })
            Building(9, x, z, 1.25f);
        AddChild(new DirectionalLight3D { RotationDegrees = new(-48, -35, 0), LightEnergy = 1.28f });
    }

    Node3D Building(int tile, float x, float z, float size)
    {
        var root = new Node3D { Position = Ground(x, z) };
        AddChild(root);
        Illustration(root, tile, size);
        Shadow(root, size * .41f);
        return root;
    }

    static readonly Rect2[] Regions = {
            new(42,72,402,378), new(497,24,537,470), new(1040,0,496,496),
            new(27,544,470,455), new(571,516,370,506), new(1100,516,370,508)
        };

    void Illustration(Node3D root, int tile, float size)
    {
        bool prop = tile >= 6;
        int cell = prop ? 627 : 512, columns = prop ? 2 : 3;
        if (prop) tile -= 6;
        var sprite = new Sprite3D
        {
            Texture = prop ? yard : atlas,
            RegionEnabled = true,
            RegionRect = prop ? new Rect2(tile % columns * cell + 2, tile / columns * cell + 2, cell - 4, cell - 4) : Regions[tile],
            PixelSize = size / (cell - 4),
            Offset = new Vector2(0, prop ? cell * .43f : Regions[tile].Size.Y * .43f),
            Rotation = camera.Rotation,
            AlphaCut = SpriteBase3D.AlphaCutMode.Discard,
            AlphaScissorThreshold = .48f,
            TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmaps
        };
        root.AddChild(sprite);
        if (!prop && tile is 4 or 5) trees.Add((sprite, root.Position.X * .47f + root.Position.Z * .32f, tile == 4 ? .012f : .006f));
    }

    // Drape the contact patch over the meadow so uphill edges cannot cut through a sphere.
    static MeshInstance3D Shadow(Node3D root, float radius, bool moving = false)
    {
        var plane = new PlaneMesh { Size = new(radius * 2, radius * 2), SubdivideWidth = 9, SubdivideDepth = 9 };
        var arrays = plane.GetMeshArrays();
        var vertices = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        var colors = new Color[vertices.Length];
        for (int i = 0; i < vertices.Length; i++)
        {
            var v = vertices[i];
            float opacity = .46f * (1 - SmoothStep(.25f, 1, v.Length() / radius));
            colors[i] = new Color(.05f, .09f, .02f, opacity);
            var p = root.Position + v;
            vertices[i].Y = (moving ? 0 : Height(p.X, p.Z) - root.Position.Y) + .014f;
        }
        arrays[(int)Mesh.ArrayType.Vertex] = vertices;
        arrays[(int)Mesh.ArrayType.Color] = colors;
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        var contact = new MeshInstance3D
        {
            Name = "Contact",
            Mesh = mesh,
            MaterialOverride = new StandardMaterial3D
            {
                VertexColorUseAsAlbedo = true,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded
            }
        };
        root.AddChild(contact);
        return contact;
    }

    static void Box(Node3D parent, Vector3 pos, Vector3 size, string color)
    {
        parent.AddChild(new MeshInstance3D
        {
            Mesh = new BoxMesh { Size = size },
            Position = pos,
            MaterialOverride = new StandardMaterial3D { AlbedoColor = Color.FromHtml(color) }
        });
    }

    void UpdatePlots()
    {
        for (int i = 0; i < 2; i++)
        {
            int count = town.Built[i];
            int stage = count * 2 + (town.Active[i] ? 1 : 0);
            if (stages[i] == stage) continue;
            stages[i] = stage;
            var plot = plots[i];
            foreach (Node child in plot.GetChildren())
                if (child.Name != "Contact") child.QueueFree();
            int tile = count switch { 0 => 6, 1 => 7, 2 => 3, _ => 2 };
            Illustration(plot, tile, count == 0 ? 3.05f : 3.65f);
            for (int j = 0; j < count; j++) Box(plot, new(-1, .16f + j * .14f, .38f), new(1, .12f, .25f), "fdbb65");
        }
    }
}
