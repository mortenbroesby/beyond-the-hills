using Godot;
using System;

public partial class Valley
{
    const string Gear = "M10 2h4l.6 2.7 2 .9 2.4-1.4 2.5 3.2-1.7 2.1.4 2.1 2.3 1.4-1.4 4-2.7-.2-1.5 1.6.1 2.5-4 1.1-1.4-2.2-2-.4-2.2 1.5-3-2.8 1.2-2.5-.8-2L2 13V9l2.7-.6 1-1.8-1-2L8 3l2 1z M15 12a3 3 0 1 1-6 0 3 3 0 1 1 6 0";
    const string Preferences = "user://preferences.cfg";
    readonly ConfigFile preferences = new();
    Control? overlay, returnFocus;
    bool reverse, tips, reduceMotion;

    void StartScreen()
    {
        GetTree().AutoAcceptQuit = false;
        preferences.Load(Preferences);
        reduceMotion = preferences.GetValue("view","reduceMotion",false).AsBool();
        reverse = preferences.GetValue("view","reverse",false).AsBool();
        tips = preferences.GetValue("view","tips",true).AsBool();
        Place(hud,title,0,0,1280,720);
        void Painting(string asset, int x, int y, int w, int h)
        {
            Place(title,new TextureRect {
                Texture = GD.Load<Texture2D>($"res://ArtWork/{asset}.png"),
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                TextureFilter = CanvasItem.TextureFilterEnum.LinearWithMipmaps,
                MouseFilter = Control.MouseFilterEnum.Ignore
            },x,y,w,h);
        }
        Painting("Vista",0,0,1280,720);
        Painting("Logo",22,12,412,275);
        var play = ActionButton(title,"Play","Play",38,438,275,StartGame,true,66,26);
        Icon(play,"M6 3L20 12 6 21Z",true);
        var options = ActionButton(title,"Settings","Settings",38,518,275,Settings,false,66,25);
        Icon(options,Gear);
        var quit = ActionButton(title,"Quit","Quit",38,598,275,RequestQuit,false,66,25);
        Icon(quit,"M11 3H4V21H11 M10 12H21M16 7L21 12 16 17");
        play.GrabFocus();
    }

    void StartGame()
    {
        title.Hide();
        game.Show();
        playing = true;
        if (tips) ShowTip();
    }

    Panel Dialog(string heading, int height)
    {
        returnFocus = GetViewport().GuiGetFocusOwner();
        (playing ? game : title).ProcessMode = ProcessModeEnum.Disabled;
        overlay = Place(hud,new ColorRect { Name = "Dialog", Color = Color.FromHtml("082e23a6") },0,0,1280,720);
        var panel = Card(overlay,370,(720-height)/2,540,height);
        Caption(panel,heading,30,18,475,48,28);
        dragging = false;
        return panel;
    }

    void CloseDialog()
    {
        if (overlay == null) return;
        overlay.Hide();
        overlay.Name = "Closing";
        overlay.QueueFree();
        overlay = null;
        (playing ? game : title).ProcessMode = ProcessModeEnum.Inherit;
        returnFocus?.GrabFocus();
    }

    void ShowTip()
    {
        var panel = Dialog("Your first delivery",264);
        Caption(panel,"Your crew shares the work. Choose a name to\nfollow a worker. Select a bakery and use Build\nor Prioritise to direct planks. Suspend keeps\ninstalled planks in place.",30,70,485,111);
        ActionButton(panel,"Back","Got it",30,195,480,CloseDialog,true,48).GrabFocus();
    }

    void Settings()
    {
        int height = playing ? 414 : 339;
        var panel = Dialog("Settings",height);
        void Toggle(string name, string label, int y, Func<bool> read, Action toggle)
        {
            Caption(panel,label,30,y,315,44);
            string Value() => read() ? "On" : "Off";
            Button button = null!;
            button = ActionButton(panel,name,Value(),364,y,146, () => {
                toggle();
                button.Text = Value();
                preferences.SetValue("view",name,read());
                if (preferences.Save(Preferences) != Error.Ok) GD.PushWarning("Unable to save preferences");
            });
        }
        Toggle("reverse","Reverse scroll zoom",80, () => reverse, () => reverse = !reverse);
        Toggle("tips","Show first delivery tip",139, () => tips, () => tips = !tips);
        Toggle("reduceMotion","Reduce ambient motion",198, () => reduceMotion, () => reduceMotion = !reduceMotion);
        if (playing)
        {
            ActionButton(panel,"Reset","New valley",30,263,230, () => Confirm("Start a new valley?",Reset));
            ActionButton(panel,"Quit","Quit game",280,263,230,RequestQuit);
        }
        ActionButton(panel,"Back","Back",30,height-72,480,CloseDialog,true,48).GrabFocus();
    }

    void Confirm(string heading, Action run)
    {
        CloseDialog();
        var panel = Dialog(heading,214);
        Caption(panel,"This valley and its progress will be lost.",30,74,485,44);
        ActionButton(panel,"Back","Keep playing",30,139,230,CloseDialog,true,48).GrabFocus();
        ActionButton(panel,"Confirm","Confirm",280,139,230, () => { CloseDialog(); run(); },false,48);
    }

    void Reset()
    {
        town = new();
        selected = buildings[0];
        speed = 1;
        paused = false;
        selectedWorker = 0;
        ResetPorters();
        ResetScenery();
        Home();
    }

    void RequestQuit()
    {
        if (playing) Confirm("Leave the valley?", () => GetTree().Quit());
        else GetTree().Quit();
    }

    public override void _Notification(int what)
    {
        if (what == NotificationWMCloseRequest) RequestQuit();
    }
}
