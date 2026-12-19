using Hills;
using Godot;
using System;

public partial class Valley
{
    const string Pine = "084b39", Ivory = "fff9e6";
    readonly CanvasLayer hud = new() { Name = "CanvasLayer" };
    readonly Control title = new() { Name = "Title" }, game = new() { Name = "Game" };
    readonly Button[] markers = new Button[Gates.Length];
    Button[] crew = null!;
    Button supply = null!, pause = null!, multiplier = null!, follow = null!, order = null!, suspend = null!;
    Label detail = null!, buildingName = null!, progress = null!;
    TextureRect portrait = null!;
    ProgressBar bar = null!;
    Location selected = null!;
    bool playing, paused;

    static StyleBoxFlat Frame(string fill, int radius = 12)
    {
        var box = new StyleBoxFlat { BgColor = Color.FromHtml(fill), ShadowColor = Color.FromHtml("142d253d"), ShadowSize = 5 };
        box.SetCornerRadiusAll(radius);
        return box;
    }

    static T Place<T>(Node parent, T item, int x, int y, int w, int h) where T : Control
    {
        parent.AddChild(item);
        item.Position = new(x,y);
        item.Size = new(w,h);
        return item;
    }

    static Panel Card(Control parent, int x, int y, int w, int h)
    {
        var panel = Place(parent, new Panel(), x,y,w,h);
        panel.AddThemeStyleboxOverride("panel", Frame(Ivory, 16));
        return panel;
    }

    static Label Caption(Control parent, string text, int x, int y, int w, int h, int font = 18)
    {
        var label = Place(parent, new Label { Text = text, VerticalAlignment = VerticalAlignment.Center }, x,y,w,h);
        label.AddThemeColorOverride("font_color", Color.FromHtml(Pine));
        label.AddThemeFontSizeOverride("font_size", font);
        return label;
    }

    static Button ActionButton(Control parent, string name, string text, int x, int y, int w, Action run,
        bool primary = false, int h = 42, int font = 17)
    {
        var button = Place(parent, new Button { Name = name, Text = text }, x,y,w,h);
        void Style(string state, string bg, string fg)
        {
            var surface = Frame(bg, 10);
            if (h >= 60) surface.ContentMarginLeft = surface.ContentMarginRight = 20;
            button.AddThemeStyleboxOverride(state, surface);
            button.AddThemeColorOverride(state == "normal" ? "font_color" : $"font_{state}_color", Color.FromHtml(fg));
        }
        Style("normal", primary ? Pine : Ivory, primary ? Ivory : Pine);
        Style("hover", primary ? "14674c" : "e2efd2", primary ? Ivory : Pine);
        Style("pressed", "183f32", Ivory);
        Style("disabled", "e6e5d4", "536357");
        var focus = Frame("00000000");
        focus.ShadowSize = 0;
        focus.BorderColor = Color.FromHtml("79bd89");
        focus.SetBorderWidthAll(3);
        button.AddThemeStyleboxOverride("focus", focus);
        button.AddThemeFontSizeOverride("font_size", font);
        button.Pressed += run;
        return button;
    }

    static void Icon(Button button, string path, bool light = false)
    {
        var image = new Image();
        string color = light ? Ivory : Pine;
        image.LoadSvgFromString($"<svg xmlns='http://www.w3.org/2000/svg' width='28' height='28' viewBox='0 0 24 24'><path d='{path}' fill='none' stroke='#{color}' stroke-width='2.4' stroke-linejoin='round' stroke-linecap='round'/></svg>");
        button.Icon = ImageTexture.CreateFromImage(image);
        button.AddThemeConstantOverride("h_separation", 18);
    }

    void Controls()
    {
        AddChild(hud);
        Place(hud, game, 0,0,1280,720);
        game.MouseFilter = Control.MouseFilterEnum.Ignore;
        game.Hide();
        CreateOverview();

        var clock = Card(game, 897,18,363,62);
        pause = ActionButton(clock,"Pause","",10,10,93, Pause, true);
        multiplier = ActionButton(clock,"Speed","",112,10,64, () => speed = speed == 1 ? 3 : 1);
        ActionButton(clock,"Centre","Centre",185,10,96,Home);
        var settings = ActionButton(clock,"Settings","",290,10,62,Settings);
        settings.TooltipText = "Settings";
        settings.IconAlignment = HorizontalAlignment.Center;
        Icon(settings, Gear);

        crew = new Button[town.Workers.Count];
        int panelHeight = 68 + crew.Length * 40;
        var tracker = Card(game,20,702-panelHeight,358,panelHeight);
        for (int i = 0; i < crew.Length; i++)
        {
            int index = i;
            var worker = town.Workers[i];
            var row = ActionButton(tracker,"Crew" + worker.Name,"",10,8 + i*40,338, () => {
                selectedWorker = index;
                following = true;
            },false,36,16);
            row.Alignment = HorizontalAlignment.Left;
            row.AddThemeConstantOverride("h_separation",10);
            var swatch = new GradientTexture2D { Width = 12, Height = 22,
                Gradient = new Gradient { Colors = new[] { CapColor(i), CapColor(i) } } };
            row.Icon = swatch;
            crew[i] = row;
        }
        follow = ActionButton(tracker,"Follow","",10,panelHeight-54,168, () => following = !following,true);
        ActionButton(tracker,"Tip","Delivery tip",188,panelHeight-54,160,ShowTip);
        for (int i = 0; i < markers.Length; i++)
        {
            int index = i;
            markers[i] = ActionButton(game,$"Marker{i+1}",(i+1).ToString(),0,0,34, () => selected = buildings[index],true,34);
        }
        var site = Card(game,948,512,312,190);
        portrait = Place(site, new TextureRect {
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered
        },12,6,66,54);
        buildingName = Caption(site,"",88,10,205,44,22);
        supply = ActionButton(site,"Logging","",12,132,288, () => town.Supply = !town.Supply,true);
        millGoods = ActionButton(site,"MillGoods","View goods",12,132,288,Goods,true);
        progress = Caption(site,"",16,58,284,37);
        detail = Caption(site,"",16,90,280,30,16);
        bar = Place(site, new ProgressBar { MaxValue = Economy.Required, ShowPercentage = false },16,98,280,14);
        bar.AddThemeStyleboxOverride("background",Frame("dedfcc",7));
        bar.AddThemeStyleboxOverride("fill",Frame(Pine,7));
        order = ActionButton(site,"Order","",12,132,140, () => Order(selected.Site!.Value),true);
        suspend = ActionButton(site,"Suspend","Suspend",160,132,140, () => town.Cancel(selected.Site!.Value));
        StartScreen();
    }

    void Refresh()
    {
        foreach (var (resource, button) in stockButtons)
            button.Text = $"{resource.Name}   {resource.Stock()}";
        supply.Text = town.Supply ? "Stop logging" : "Resume logging";
        pause.Text = paused ? "Resume" : "Pause";
        multiplier.Text = speed == 3 ? "3×" : "1×";
        for (int i = 0; i < crew.Length; i++)
        {
            var worker = town.Workers[i];
            crew[i].Text = $"{worker.Name}   ·   {worker.Status}";
        }
        follow.Text = following ? "Release" : $"Follow {town.Workers[selectedWorker].Name}";
        for (int i = 0; i < markers.Length; i++)
        {
            var point = camera.UnprojectPosition(plots[i].Position);
            markers[i].Position = point + new Vector2(-52, -12);
            markers[i].Visible = point.Y > 80 && point.Y < 650 && point.X > 52 && point.X < 1280
                && (point.Y < 510 || point.X < 960) && (point.Y < 590 || point.X > 420);
            markers[i].Modulate = selected.Site == i ? Colors.White : new Color(1,1,1,.8f);
        }
        buildingName.Text = selected.Title;
        portrait.Texture = selected.Icon;
        supply.Visible = selected.Root == woodcutter;
        millGoods.Visible = selected.Root == mill;
        bar.Visible = order.Visible = suspend.Visible = selected.Site.HasValue;
        progress.Text = Summary(selected);
        detail.Visible = !selected.Site.HasValue;
        if (selected.Site is not int site)
        {
            detail.Text = supply.Visible ? $"{town.Harvested} logs harvested" : "1 log makes 1 plank";
            return;
        }
        int count = town.Built[site];
        bool complete = count == Economy.Required;
        bool active = town.Active[site];
        bar.Value = count;
        order.Text = complete ? "Built" : !active ? (count == 0 ? "Build" : "Resume") : Priority(site) ? "Priority" : "Prioritise";
        order.Disabled = complete || (active && Priority(site));
        suspend.Disabled = !active || complete;
    }
}
