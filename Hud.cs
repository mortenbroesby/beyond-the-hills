using Hills;
using Godot;
using System;

public partial class Valley
{
    readonly CanvasLayer hud = new() { Name = "CanvasLayer" };
    readonly Button[] order = new Button[2], cancel = new Button[2];
    Button supply = null!, pause = null!, multiplier = null!, follow = null!;
    readonly Label[] flags = new Label[2];
    Label activity = null!, stock = null!;

    static StyleBoxFlat Frame(string fill, int stroke = 2)
    {
        var box = new StyleBoxFlat
        {
            BgColor = Color.FromHtml(fill),
            BorderColor = Color.FromHtml("cf9b51"),
            ShadowColor = Color.FromHtml("23170766"),
            ShadowSize = 4
        };
        box.SetBorderWidthAll(stroke);
        box.SetCornerRadiusAll(6);
        box.SetContentMarginAll(8);
        return box;
    }

    Button ActionButton(string text, int x, int y, int width, Action run)
    {
        var button = new Button { Text = text, Position = new(x, y), Size = new(width, 44), FocusMode = Control.FocusModeEnum.None };
        button.AddThemeStyleboxOverride("normal", Frame("352318f5"));
        button.AddThemeStyleboxOverride("hover", Frame("694321"));
        button.AddThemeStyleboxOverride("pressed", Frame("934c27"));
        button.AddThemeStyleboxOverride("disabled", Frame("244334"));
        button.AddThemeColorOverride("font_color", Color.FromHtml("ffebbf"));
        button.AddThemeColorOverride("font_disabled_color", Color.FromHtml("cfe9c0"));
        button.Pressed += run;
        hud.AddChild(button);
        return button;
    }

    Label Plaque(int x, int y, int width)
    {
        var label = new Label
        {
            Position = new(x, y),
            Size = new(width, 44),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        label.AddThemeStyleboxOverride("normal", Frame("1f3025f5"));
        label.AddThemeColorOverride("font_color", Color.FromHtml("ffdf99"));
        label.MouseFilter = Control.MouseFilterEnum.Ignore;
        hud.AddChild(label);
        return label;
    }

    void Controls()
    {
        AddChild(hud);
        stock = Plaque(18, 16, 362);
        supply = ActionButton("", 388, 16, 163, () => town.Supply = !town.Supply);
        pause = ActionButton("", 838, 16, 95, Pause);
        multiplier = ActionButton("", 940, 16, 66, () => speed = speed == 1 ? 3 : 1);
        ActionButton("Centre", 1013, 16, 101, Home);
        ActionButton("New valley", 1121, 16, 140, () => { town = new(); speed = 1; Home(); });
        activity = Plaque(18, 658, 310);
        follow = ActionButton("", 335, 658, 124, () => following = !following);
        for (int i = 0; i < 2; i++)
        {
            flags[i] = Plaque(0, 0, 45);
            flags[i].Text = (i + 1).ToString();
            flags[i].Size = new(44, 40);
            int index = i;
            order[i] = ActionButton("", 509 + i * 385, 658, 268, () => Order(index));
            cancel[i] = ActionButton("Cancel", 782 + i * 385, 658, 93, () => town.Cancel(index));
        }
    }

    void Refresh()
    {
        stock.Text = $"Sawmill     {town.Logs} logs     •     {town.Planks} planks     •     {town.Deliveries}/6 used";
        supply.Text = town.Supply ? "Stop logging" : "Resume logging";
        pause.Text = speed == 0 ? "Play" : "Pause";
        multiplier.Text = speed == 3 ? "1×" : "3×";
        activity.Text = town.Deliveries == 6 ? "Both bakeries built" : $"Marta    •    {town.Status}";
        follow.Text = following ? "Release" : "Follow";
        for (int i = 0; i < 2; i++)
        {
            int count = town.Built[i];
            bool complete = count == Economy.Required;
            var point = camera.UnprojectPosition(plots[i].Position);
            flags[i].Position = point + new Vector2(32, -12);
            flags[i].Visible = point.Y > 78 && point.Y < 610;
            flags[i].Modulate = town.Active[i] ? Colors.White : new Color(1, 1, 1, .75f);
            string verb = complete ? "Built" : !town.Active[i] ? (count == 0 ? "Build" : "Resume") :
                town.Priority == i || !town.Active[1 - i] || town.Built[1 - i] == Economy.Required
                    ? "Priority" : "Prioritise";
            order[i].Text = $"{verb}    •    Bakery {i + 1}     {count}/3";
            order[i].Disabled = complete;
            cancel[i].Disabled = !town.Active[i] || complete;
        }
    }
}
