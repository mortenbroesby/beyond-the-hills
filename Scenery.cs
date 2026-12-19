using Godot;
using System.Collections.Generic;
using static Godot.Mathf;

public partial class Valley
{
    readonly List<(Sprite3D Tree, float Phase, float Bend)> trees = new();
    readonly MultiMesh spray = new();
    ShaderMaterial meadowMaterial = null!;
    double ambientTime;

    void CreateSpray()
    {
        // Anchor at the bottom of the spillway in the mill's atlas region, in camera space.
        var millArt = mill.GetChild<Sprite3D>(0);
        Vector2 outlet = new Vector2(180, 438) - millArt.RegionRect.Size / 2;
        Vector3 anchor = new(outlet.X, millArt.Offset.Y - outlet.Y, 3);
        spray.TransformFormat = MultiMesh.TransformFormatEnum.Transform3D;
        spray.Mesh = new QuadMesh {
            Material = new StandardMaterial3D {
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                AlbedoColor = new Color(.84f, .98f, 1, .7f)
            }
        };
        spray.InstanceCount = 28;
        AddChild(new MultiMeshInstance3D {
            Name = "MillSpray", Multimesh = spray,
            Position = mill.Position + camera.Basis * (anchor * millArt.PixelSize),
            Basis = camera.Basis
        });
        ResetScenery();
    }

    void ResetScenery()
    {
        ambientTime = 0;
        AnimateValley(0);
    }

    void AnimateValley(float delta)
    {
        // Ambient movement follows real seconds, independent of the production multiplier.
        ambientTime += delta;
        float t = (float)ambientTime;
        meadowMaterial.SetShaderParameter("flow", t);
        foreach (var (tree, phase, bend) in trees)
        {
            float sway = bend * (Sin(t * 1.4f + phase) + .28f * Sin(t * 3.2f + phase * 2));
            var basis = camera.Basis;
            basis.Y += basis.X * sway;
            tree.Basis = basis;
        }
        for (int i = 0; i < spray.InstanceCount; i++)
        {
            float u = PosMod(t * (1.45f + i % 4 * .2f) + i * .618f, 1);
            float x = Sin(i * 19) * .11f;
            float y = .68f * (1 - u * u);
            float width = .014f, height = .065f + .07f * u;
            if (i % 3 == 0)
            {
                // Short ballistic arcs on either side of the impact.
                x *= 1 + 1.65f * u;
                y = .63f * u * (1 - u);
                width = height = .028f * (1 - u * .65f);
            }
            spray.SetInstanceTransform(i, new Transform3D(Basis.FromScale(new(width,height,1)), new(x,y,0)));
        }
    }
}
