using Godot;
using static Godot.Mathf;

public partial class Valley
{
    readonly Node3D porter = new(), rig = new();
    readonly Node3D[] feet = new Node3D[2];
    Node3D log = null!, plank = null!;
    float gait;

    static MeshInstance3D Part(Node3D parent, Mesh mesh, Vector3 pos, string color)
    {
        var shape = new MeshInstance3D
        {
            Mesh = mesh,
            Position = pos,
            MaterialOverride = new StandardMaterial3D { AlbedoColor = Color.FromHtml(color) }
        };
        parent.AddChild(shape);
        return shape;
    }
    static MeshInstance3D Box(Node3D parent, Vector3 pos, Vector3 size, string color)
        => Part(parent, new BoxMesh { Size = size }, pos, color);

    static MeshInstance3D Oval(Node3D parent, Vector3 pos, Vector3 radius, string color)
    {
        var shape = Part(parent, new SphereMesh { RadialSegments = 12, Rings = 6 }, pos, color);
        shape.Scale = radius * 2;
        return shape;
    }

    void CreatePorter()
    {
        porter.Name = "Marta";
        AddChild(porter);
        Shadow(porter, .38f);
        porter.AddChild(rig);
        for (int i = 0; i < 2; i++)
        {
            int side = i * 2 - 1;
            feet[i] = new Node3D { Position = new(side * .115f, .37f, 0) };
            rig.AddChild(feet[i]);
            Oval(feet[i], new(0, -.12f, 0), new(.108f, .18f, .12f), "27314a");
            Oval(feet[i], new(0, -.27f, .04f), new(.113f, .1f, .16f), "522b20");
            Oval(rig, new(side * .21f, .54f, .07f), new(.1f, .18f, .12f), "fff1c8");
            Oval(rig, new(side * .21f, .47f, .23f), new(.09f, .09f, .08f), "ffb579");
        }
        Oval(rig, new(0, .52f, 0), new(.24f, .27f, .2f), "236394");
        Oval(rig, new(0, .8f, 0), new(.21f, .22f, .2f), "81402a");
        Oval(rig, new(0, .82f, .1f), new(.19f, .17f, .17f), "ffc48a");
        for (int side = -1; side <= 1; side += 2)
            Oval(rig, new(side * .08f, .86f, .25f), new(.023f, .034f, .02f), "352119");
        Oval(rig, new(0, .99f, 0), new(.26f, .155f, .24f), "db2318");
        Oval(rig, new(0, .95f, .05f), new(.29f, .05f, .28f), "ff4720");
        log = Part(rig, new CylinderMesh { TopRadius = .145f, BottomRadius = .145f, Height = 1.1f },
            new(0, .62f, .3f), "92411f");
        log.RotationDegrees = new(0, 0, 90);
        for (int i = -1; i <= 1; i += 2)
            Oval(log, new(0, i * .55f, 0), new(.12f, .012f, .12f), "ffcb78");
        plank = Box(rig, new(0, .61f, .28f), new(1.3f, .11f, .29f), "ffbd55");
        porter.Position = Ground(0, 1);
    }

    void MovePorter()
    {
        var next = Ground((float)town.X, (float)town.Z);
        var delta = next - porter.Position;
        gait += delta.Length() * 8;
        porter.Position = next;
        if (delta.LengthSquared() > .000001f) rig.Rotation = new(0, Sign(delta.X) * .55f, 0);
        float swing = delta.LengthSquared() > .000001f ? Sin(gait) * .65f : 0;
        feet[0].Rotation = new(swing, 0, 0);
        feet[1].Rotation = new(-swing, 0, 0);
        rig.Position = new(0, Abs(swing) * .06f, 0);
        log.Visible = town.Cargo == "Log";
        plank.Visible = town.Cargo == "Plank";
    }
}
