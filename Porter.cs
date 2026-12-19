using Godot;

public partial class Valley
{
    readonly Node3D porter = new();
    readonly Sprite3D walk = new();
    Texture2D toward = null!, away = null!;
    MeshInstance3D contact = null!;
    float distance;

    // Ground contact in each 362 px cell. Mirror around Marta, not the sheet centre.
    static readonly Vector2[,] TowardFeet = {
        { new(198,351), new(178,341), new(154,356), new(133,341) },
        { new(198,357), new(178,339), new(154,357), new(133,341) },
        { new(198,346), new(178,336), new(154,346), new(133,330) }
    };
    static readonly Vector2[,] AwayFeet = {
        { new(213,344), new(185,340), new(158,347), new(140,342) },
        { new(213,340), new(185,337), new(158,344), new(140,337) },
        { new(213,342), new(185,338), new(158,344), new(140,338) }
    };

    void CreatePorter()
    {
        porter.Name = "Marta";
        AddChild(porter);
        // The small moving patch follows the local slope. Static patches sample the full terrain.
        contact = Shadow(porter, .34f, moving: true);
        walk.Name = "Walk";
        toward = GD.Load<Texture2D>("res://ArtWork/MartaToward.png");
        away = GD.Load<Texture2D>("res://ArtWork/MartaAway.png");
        walk.Texture = toward;
        walk.Hframes = 4;
        walk.Vframes = 3;

        walk.Rotation = camera.Rotation;
        walk.AlphaCut = SpriteBase3D.AlphaCutMode.Discard;
        walk.AlphaScissorThreshold = .44f;
        walk.TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmaps;
        porter.AddChild(walk);
        porter.Position = Ground(0, 1);
        MovePorter();
    }

    void MovePorter()
    {
        var next = Ground((float)town.X, (float)town.Z);
        var delta = next - porter.Position;
        porter.Position = next;
        const float span = .15f;
        float dx = (Height(next.X + span, next.Z) - Height(next.X - span, next.Z)) / (2 * span);
        float dz = (Height(next.X, next.Z + span) - Height(next.X, next.Z - span)) / (2 * span);
        contact.Basis = new Basis(new(1, dx, 0), Vector3.Up, new(0, dz, 1));
        if (paused) return;

        int row = town.Cargo switch { "Log" => 1, "Plank" => 2, _ => 0 };
        // Render frames can outnumber simulation ticks. Keep the current stride between steps.
        int pose = town.IsWalking ? walk.FrameCoords.X : 1;
        if (delta.LengthSquared() > .000001f)
        {
            // Follow the ground bearing. Vertical changes on a slope must not turn the worker.
            delta.Y = 0;
            walk.Texture = delta.Dot(camera.Basis.Z) < 0 ? away : toward;
            walk.FlipH = delta.Dot(camera.Basis.X) < 0;
            distance = (distance + delta.Length()) % 1.28f;
            pose = (int)(distance / .32f);
        }

        walk.FrameCoords = new Vector2I(pose, row);
        bool rear = walk.Texture == away;
        walk.PixelSize = 1.04f / (rear ? 315 : 330);
        var foot = (rear ? AwayFeet : TowardFeet)[row, pose];
        walk.Offset = new Vector2((181 - foot.X) * (walk.FlipH ? -1 : 1), foot.Y - 181);
    }
}
