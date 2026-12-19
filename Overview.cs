using Godot;
using Hills;
using System;
using System.Collections.Generic;

public partial class Valley
{
    sealed record Location(string Title, Node3D Root, Texture2D Icon, int? Site = null);
    sealed record Good(string Name, Texture2D Icon, Func<int> Stock, Func<int> Carried, Func<int> Used);

    Node3D woodcutter = null!, mill = null!;
    Button millGoods = null!;
    readonly List<Location> buildings = new();
    readonly List<Good> goods = new();
    readonly List<(Good, Button)> stockButtons = new();

    static Texture2D Timber(string shape)
    {
        var image = new Image();
        image.LoadSvgFromString($"<svg xmlns='http://www.w3.org/2000/svg' width='36' height='30' viewBox='0 0 36 30'><g fill='#b7ad78' stroke='#174637' stroke-width='1.7' stroke-linejoin='round'>{shape}</g></svg>");
        return ImageTexture.CreateFromImage(image);
    }

    void CreateOverview()
    {
        Texture2D Portrait(int tile) => new AtlasTexture { Atlas = atlas, Region = Regions[tile] };
        for (int i = 0; i < plots.Length; i++)
            buildings.Add(new Location($"Bakery {i+1}", plots[i], Portrait(2), i));
        buildings.Add(new Location("Woodcutter", woodcutter, Portrait(0)));
        buildings.Add(new Location("Sawmill", mill, Portrait(1)));
        selected = buildings[0];

        var log = Timber("<path d='M4 13L23 3Q33 1 32 14L13 25Z'/><ellipse cx='9' cy='19' rx='6' ry='7'/><circle cx='9' cy='19' r='2'/><path d='M14 16L31 7'/>");
        var plank = Timber("<path d='M2 19L22 7 34 12 34 17 14 29 2 24Z M2 13L22 1 34 6 34 11 14 23 2 18Z M2 13L14 18 34 6 M14 18V28'/>");
        goods.Add(new Good("Logs",log, () => town.Logs, () => town.Carried("Log"), () => town.Harvested - town.Logs - (town.Carried("Log"))));
        goods.Add(new Good("Planks",plank, () => town.Planks, () => town.Carried("Plank"), () => town.Deliveries));

        // Keep the map clear. Only the first four goods occupy permanent space.
        int width = Math.Min(4,goods.Count) * 146;
        var strip = Card(game,20,18,width + 258,62);
        foreach (var good in goods.GetRange(0,Math.Min(4,goods.Count)))
        {
            var button = ActionButton(strip,good.Name,"",10 + stockButtons.Count * 146,10,138,Goods);
            button.Icon = good.Icon;
            button.ClipText = true;
            button.TooltipText = "Available at the mill. Open Goods for cargo and use.";
            stockButtons.Add((good,button));
        }
        ActionButton(strip,"Goods","Goods",width+10,10,96,Goods,true);
        ActionButton(strip,"Buildings","Buildings",width+116,10,132,Buildings,true);
    }

    bool Priority(int site)
    {
        int first = town.Priority;
        return first == site || !town.Active[first] || town.Built[first] == Economy.Required;
    }

    string Summary(Location building)
    {
        if (building.Root == woodcutter) return town.Supply ? "Logging enabled" : "Logging stopped";
        if (building.Root == mill) return $"{town.Logs} logs   ·   {town.Planks} planks";
        int site = building.Site!.Value;
        int count = town.Built[site];
        string state = count == Economy.Required ? "Finished" : !town.Active[site] ? (count == 0 ? "Open site" : "Suspended")
            : Priority(site) ? "Priority" : "Waiting";
        return $"{count} / {Economy.Required} planks   ·   {state}";
    }

    static VBoxContainer Rows(Panel panel, int height = 273)
    {
        var scroll = Place(panel,new ScrollContainer {
            FollowFocus = true, HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled
        },24,107,492,height);
        var rows = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        rows.AddThemeConstantOverride("separation",10);
        scroll.AddChild(rows);
        return rows;
    }

    void Buildings()
    {
        var panel = Dialog("Buildings",465);
        Caption(panel,$"{buildings.Count} locations   ·   Select one to inspect it.",30,59,480,36,16);
        var rows = Rows(panel);
        foreach (var entry in buildings)
        {
            string key = entry.Site is int i ? $"Plot{i+1}" : entry.Title;
            var button = ActionButton(rows,key,entry.Title,0,0,460, () => {
                selected = entry;
                CloseDialog();
                Refresh();
            },false,57);
            button.CustomMinimumSize = new(0,57);
            button.Icon = entry.Icon;
            button.ExpandIcon = true;
            button.AddThemeConstantOverride("icon_max_width",58);
            button.AddThemeConstantOverride("h_separation",14);
            button.Alignment = HorizontalAlignment.Left;
            var state = Caption(button,Summary(entry),206,6,266,45,16);
            state.MouseFilter = Control.MouseFilterEnum.Ignore;
        }
        ActionButton(panel,"Back","Back",30,392,480,CloseDialog,true,48).GrabFocus();
    }

    void Goods()
    {
        var panel = Dialog("Goods",465);
        Caption(panel,"Resource",30,62,155,37,16);
        Caption(panel,"At mill",201,62,84,37,16);
        Caption(panel,"Carried",308,62,92,37,16);
        Caption(panel,"Used",436,62,74,37,16);
        var rows = Rows(panel,226);
        foreach (var good in goods)
        {
            var row = new Control { CustomMinimumSize = new(0,50) };
            rows.AddChild(row);
            Place(row,new TextureRect { Texture = good.Icon },5,10,36,30);
            Caption(row,good.Name,52,0,123,50);
            Caption(row,good.Stock().ToString(),199,0,68,50);
            Caption(row,good.Carried().ToString(),310,0,68,50).Name = good.Name + "Carried";
            Caption(row,good.Used().ToString(),428,0,45,50).Name = good.Name + "Used";
        }
        Caption(panel,"Used logs were sawn. Used planks are installed.",30,343,480,36,16);
        ActionButton(panel,"Back","Back",30,392,480,CloseDialog,true,48).GrabFocus();
    }
}
