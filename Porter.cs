using Godot;

public partial class Valley
{
    readonly Node3D[] porters = { new(), new(), new() };
    readonly Sprite3D[] walks = { new(), new(), new() };
    readonly MeshInstance3D[] contacts = new MeshInstance3D[3];
    readonly Vector3[] previous = new Vector3[3];
    readonly float[] distances = new float[3];
    Texture2D toward = null!, away = null!;

    static Color CapColor(int index) => new(index switch
    {
        1 => "439deb",
        2 => "ffbc36",
        _ => "d65e49"
    });

    // Sample in the atlas's original sRGB palette. Restrict red to the hat
    // above the face, and blue to the waistcoat between shoulders and belt.
    const string Wardrobe = """
        shader_type spatial;
        render_mode unshaded, cull_disabled;
        uniform sampler2D sheet : source_color, filter_linear_mipmap, repeat_disable;
        uniform vec4 cap : source_color;
        uniform vec4 vest : source_color;

        void fragment() {
            vec4 texel = texture(sheet, UV);
            vec3 c = texel.rgb;
            vec3 rgb = OUTPUT_IS_SRGB ? c : pow(max(c, vec3(0.0)), vec3(1.0 / 2.2));
            float y = fract(UV.y * 3.0);
            if (y < 0.34) {
                float red = smoothstep(0.04, 0.15, rgb.r - rgb.g - 2.5 * (rgb.g - rgb.b));
                c = mix(c, cap.rgb * c.r, red);
            } else if (y < 0.60) {
                float blue = smoothstep(0.01, 0.06, rgb.b - rgb.g);
                c = mix(c, vest.rgb * c.b, blue);
            }
            ALBEDO = c;
            ALPHA = texel.a;
            ALPHA_SCISSOR_THRESHOLD = 0.44;
        }
        """;

    // Ground contact in each 362 px cell. Mirror around the worker, not the sheet centre.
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
        toward = GD.Load<Texture2D>("res://ArtWork/MartaToward.png");
        away = GD.Load<Texture2D>("res://ArtWork/MartaAway.png");
        var wardrobe = new Shader { Code = Wardrobe };
        for (int i = 0; i < porters.Length; i++)
        {
            var porter = porters[i];
            porter.Name = town.Workers[i].Name;
            AddChild(porter);
            contacts[i] = Shadow(porter, .34f, moving: true);
            var walk = walks[i];
            walk.Name = "Walk";
            walk.Texture = toward;
            walk.Hframes = 4;
            walk.Vframes = 3;
            walk.Rotation = camera.Rotation;
            walk.AlphaCut = SpriteBase3D.AlphaCutMode.Discard;
            walk.AlphaScissorThreshold = .44f;
            walk.TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmaps;
            if (i != 0)
            {
                var material = new ShaderMaterial { Shader = wardrobe };
                material.SetShaderParameter("cap", CapColor(i));
                material.SetShaderParameter("vest", new Color(i == 1 ? "57f5de" : "8de264"));
                walk.MaterialOverride = material;
            }
            porter.AddChild(walk);
        }
        ResetPorters();
    }

    void ResetPorters()
    {
        for (int i = 0; i < porters.Length; i++)
        {
            var worker = town.Workers[i];
            previous[i] = new Vector3((float)worker.X, 0, (float)worker.Z);
            distances[i] = 0;
            walks[i].FlipH = false;
            walks[i].Texture = toward;
            walks[i].Frame = 1;
            if (walks[i].MaterialOverride is ShaderMaterial material)
                material.SetShaderParameter("sheet", toward);
        }
        MovePorter();
    }

    void MovePorter()
    {
        for (int i = 0; i < porters.Length; i++) MoveWorker(i);
    }

    void MoveWorker(int i)
    {
        var worker = town.Workers[i];
        var walk = walks[i];
        var location = new Vector3((float)worker.X, 0, (float)worker.Z);
        var delta = location - previous[i];
        previous[i] = location;

        // Step to opposite sides of the trail when passing. Keep the visual
        // sidestep out of the bearing and stride calculation.
        float side = 0;
        for (int j = 0; j < porters.Length; j++)
        {
            if (i == j) continue;
            var other = town.Workers[j];
            float gap = location.DistanceTo(new Vector3((float)other.X, 0, (float)other.Z));
            side += (i < j ? -.38f : .38f) * (1 - Mathf.SmoothStep(0, 1.4f, gap));
        }
        var lateral = camera.Basis.Z;
        lateral.Y = 0;
        var offset = location + lateral.Normalized() * side;
        var next = Ground(offset.X, offset.Z);
        porters[i].Position = next;
        var contact = contacts[i];
        const float span = .15f;
        float dx = (Height(next.X + span, next.Z) - Height(next.X - span, next.Z)) / (2 * span);
        float dz = (Height(next.X, next.Z + span) - Height(next.X, next.Z - span)) / (2 * span);
        contact.Basis = new Basis(new(1, dx, 0), Vector3.Up, new(0, dz, 1));

        int row = worker.Cargo switch { "Log" => 1, "Plank" => 2, _ => 0 };
        // Render frames can outnumber simulation ticks. Keep the current stride between steps.
        int pose = worker.IsWalking ? walk.FrameCoords.X : 1;
        if (delta.LengthSquared() > .000001f)
        {
            var sheet = delta.Dot(camera.Basis.Z) < 0 ? away : toward;
            if (walk.Texture != sheet)
            {
                walk.Texture = sheet;
                if (walk.MaterialOverride is ShaderMaterial material)
                    material.SetShaderParameter("sheet", sheet);
            }
            walk.FlipH = delta.Dot(camera.Basis.X) < 0;
            distances[i] = (distances[i] + delta.Length()) % 1.28f;
            pose = (int)(distances[i] / .32f);
        }

        walk.FrameCoords = new Vector2I(pose, row);
        bool rear = walk.Texture == away;
        walk.PixelSize = 1.04f / (rear ? 315 : 330);
        var foot = (rear ? AwayFeet : TowardFeet)[row, pose];
        walk.Offset = new Vector2((181 - foot.X) * (walk.FlipH ? -1 : 1), foot.Y - 181);
    }
}
