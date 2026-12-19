using Godot;
using Hills;
using static Godot.Mathf;

public partial class Valley : Node3D
{
    Economy town = new();
    readonly Camera3D camera = new()
    {
        Projection = Camera3D.ProjectionType.Orthogonal,
        Size = 13.5f,
        RotationDegrees = new(-36, 0, 0)
    };
    float zoom = 13.5f;
    Vector3 focus = new(0, .7f, 0);
    bool following, dragging;
    Vector2 press;
    double speed = 1;

    public override void _Ready()
    {
        AddChild(camera);
        Landscape();
        CreatePorter();
        Controls();
        UpdatePlots();
        FrameCamera(1);
        Refresh();
    }

    public override void _Process(double delta)
    {
        town.Tick(delta * speed);
        MovePorter();
        UpdatePlots();
        FrameCamera((float)delta);
        Refresh();
    }

    void FrameCamera(float delta)
    {
        float blend = 1 - Exp(-10 * delta);
        if (following) focus = focus.Lerp(porter.Position + Vector3.Up, blend);
        camera.Size = Lerp(camera.Size, zoom, blend);
        camera.Position = focus + camera.Basis.Z * 28;
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventKey { Pressed: true, Echo: false } key)
        {
            switch (key.Keycode)
            {
                case Key.Space: Pause(); break;
                case Key.Home: Home(); break;
                case Key.F: following = !following; break;
                case Key.Escape: GetTree().Quit(); break;
            }
        }
        if (e is InputEventMouseButton m)
        {
            if (m.Pressed && m.ButtonIndex == MouseButton.WheelUp) zoom = Max(5, zoom * .87f);
            if (m.Pressed && m.ButtonIndex == MouseButton.WheelDown) zoom = Min(16, zoom * 1.14f);
            if (m.ButtonIndex != MouseButton.Left) return;
            dragging = m.Pressed;
            if (m.Pressed) press = m.Position;
            else if (press.DistanceTo(m.Position) < 6)
            {
                if (camera.UnprojectPosition(porter.Position + Vector3.Up * .55f).DistanceTo(m.Position) < 38)
                    following = !following;
                else for (int i = 0; i < 2; i++)
                        if (camera.UnprojectPosition(plots[i].Position + Vector3.Up * .6f).DistanceTo(m.Position) < 75)
                            Order(i);
            }
        }
        if (e is InputEventMouseMotion motion && dragging && motion.ButtonMask.HasFlag(MouseButtonMask.Left))
        {
            following = false;
            focus -= new Vector3(motion.Relative.X, 0, motion.Relative.Y / .588f) * camera.Size / GetViewport().GetVisibleRect().Size.Y;
            focus = focus.Clamp(new Vector3(-7, -1, -5), new(7, 2, 5));
        }
    }

    void Home() { following = false; focus = new(0, .7f, 0); zoom = 13.5f; }
    void Order(int i) { town.Place(i); town.Prioritize(i); }
    void Pause() => speed = speed == 0 ? 1 : 0;
}
