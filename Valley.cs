using Godot;
using Hills;
using static Godot.Mathf;

public partial class Valley : Node3D
{
    const float HomeSize = 15.5f;
    static readonly Vector3 HomeFocus = new(.55f, 1.1f, -.55f);
    Economy town = new();
    readonly Camera3D camera = new()
    {
        Projection = Camera3D.ProjectionType.Orthogonal,
        Size = HomeSize,
        RotationDegrees = new(-RadToDeg(Atan(1 / Sqrt(2))), 45, 0)
    };
    float zoom = HomeSize;
    Vector3 focus = HomeFocus;
    int selectedWorker;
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
        if (!playing || overlay != null) return;
        if (!paused)
        {
            town.Tick(delta * speed);
            if (!reduceMotion) AnimateValley((float)delta);
        }
        MovePorter();
        UpdatePlots();
        FrameCamera((float)delta);
        Refresh();
    }

    void FrameCamera(float delta)
    {
        float blend = 1 - Exp(-10 * delta);
        if (following) focus = focus.Lerp(porters[selectedWorker].Position + Vector3.Up, blend);
        camera.Size = Lerp(camera.Size, zoom, blend);
        camera.Position = focus + camera.Basis.Z * 28;
    }

    public override void _Input(InputEvent e)
    {
        // Space pauses even after a mouse click focused a button. Enter activates focused UI.
        if (playing && overlay == null && e is InputEventKey { Keycode: Key.Space } key)
        {
            if (key.Pressed && !key.Echo) Pause();
            GetViewport().SetInputAsHandled();
        }
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e.IsActionPressed("ui_cancel"))
        {
            if (overlay != null) CloseDialog();
            else if (playing) Settings();
            else RequestQuit();
            return;
        }
        if (!playing || overlay != null) return;
        if (e is InputEventKey { Pressed: true, Echo: false } key)
        {
            switch (key.Keycode)
            {
                case Key.Home: Home(); break;
                case Key.B: Buildings(); break;
                case Key.G: Goods(); break;
                case Key.F: following = !following; break;
            }
        }
        if (e is InputEventMouseButton m)
        {
            if (m.Pressed && m.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown)
                zoom = (m.ButtonIndex == MouseButton.WheelUp) != reverse ? Max(5, zoom * .87f) : Min(16, zoom * 1.14f);
            if (m.ButtonIndex != MouseButton.Left) return;
            dragging = m.Pressed;
            if (m.Pressed) press = m.Position;
            else if (press.DistanceTo(m.Position) < 6)
            {
                // Measure hits in the same camera plane and world units as the illustrations.
                float pixels = GetViewport().GetVisibleRect().Size.Y / camera.Size;
                Vector2 Offset(Node3D node) => (m.Position - camera.UnprojectPosition(node.Position)) / pixels;
                int hit = -1;
                float closest = float.PositiveInfinity;
                for (int i = 0; i < porters.Length; i++)
                {
                    Vector2 d = Offset(porters[i]) + new Vector2(0, .48f);
                    float score = d.LengthSquared();
                    if (Abs(d.X) > .43f || Abs(d.Y) > .64f || score >= closest) continue;
                    closest = score;
                    hit = i;
                }
                if (hit >= 0)
                {
                    following = selectedWorker != hit || !following;
                    selectedWorker = hit;
                    Refresh();
                }
                else
                {
                    foreach (var building in buildings)
                    {
                        float height = building.Site is int i && town.Built[i] == 0 ? 1.6f : 2.85f;
                        float width = building.Site.HasValue ? 2.8f : 3.6f;
                        if (!new Rect2(-width / 2, -height, width, height + .18f).HasPoint(Offset(building.Root))) continue;
                        selected = building;
                        break;
                    }
                }
            }
        }
        if (e is InputEventMouseMotion motion && dragging && motion.ButtonMask.HasFlag(MouseButtonMask.Left))
        {
            following = false;
            // Intersect parallel view rays with a horizontal plane, independent of yaw and zoom.
            var plane = new Plane(Vector3.Up, focus.Y);
            Vector3 OnPlane(Vector2 p) => plane.IntersectsRay(camera.ProjectRayOrigin(p), camera.ProjectRayNormal(p)) ?? focus;
            focus -= OnPlane(motion.Position) - OnPlane(motion.Position - motion.Relative);
            focus = focus.Clamp(new Vector3(-7, -1, -5), new(7, 2, 5));
        }
    }

    void Home() { following = false; focus = HomeFocus; zoom = HomeSize; }
    void Order(int i) { town.Place(i); town.Prioritize(i); }
    void Pause() => paused = !paused;
}
