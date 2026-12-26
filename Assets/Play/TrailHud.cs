using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        enum TrailPage { Walk, Tools, Cook, Letter, Neighbour, Sleep, Found, Table, Mill }
        TrailPage trailPage;
        bool previewHome,skyMenu,showTrailTime;
        string siteNotes;

        void CloseTrail()
        {
            trailPage=TrailPage.Walk;
            Map();
        }

        void TrailHeader()
        {
            HudPanel(10,6,162,60);
            Picture(new Rect(13,9,54,54),world.SkyClock());
            Label(66,12,98,22,$"{town.CurrentSeason} {town.SeasonDay}",15,true,Cream);
            string phase=town.MoonUp ? "Night" : town.Phase;
            Label(66,32,98,26,paused ? "Paused" : showTrailTime ? $"{town.Hour:00}:{town.Minute:00}" : phase,17,true,Gold);
            if(ActionAt(new Rect(10,6,162,60),"Sky clock")) skyMenu=!skyMenu;
            if(skyMenu)
            {
                HudPanel(10,71,162,110);
                if(Button(18,79,146,paused ? "Play" : "Pause",true)) paused=!paused;
                if(Button(18,129,146,showTrailTime ? "Hide time" : "Show time",size:16))
                    TogglePreference("trail-time",ref showTrailTime);
            }
            if(Button(W-94,14,84,"Settings",size:16)) Settings();
            if(town.BuildingStop || target.HasValue || trailPage!=TrailPage.Walk) return;
            float x=W-151;
            var mail=new Rect(x,12,50,48);
            Outline(mail,Pine,town.UnreadLetters>0 ? Brass : Line,23);
            Outline(new Rect(x+12,27,26,18),Pine,Cream,3);
            for(int i=0;i<6;i++)
            {
                Box(new Rect(x+14+i*2,28+i,3,2),Cream,0);
                Box(new Rect(x+33-i*2,28+i,3,2),Cream,0);
            }
            if(town.UnreadLetters>0)
            {
                Box(new Rect(x+32,9,22,22),Gold,11);
                Label(x+32,9,22,22,town.UnreadLetters.ToString(),14,true,Ink);
            }
            if(ActionAt(mail,MailLabel)) ShowInnPage(InnPage.Inbox);
        }

        void JourneyHud()
        {
            float left=(W-370)/2;
            TrailHeader();
            bool toolsOpen=trailPage==TrailPage.Tools;
            if(!toolsOpen && trailPage!=TrailPage.Walk) { TrailCard(left); return; }
            if(WalkingMode) WalkControls();
            if(!toolsOpen)
            {
                TurnKey(W-128,H-217,-1);
                TurnKey(W-70,H-217,1);
            }
            var runa=town.Workers[town.Controlled];
            bool busy=town.BuildingStop || target.HasValue || runa.Task==Work.Fishing;
            float y=H-(busy ? 152 : toolsOpen ? 204 : 116);
            HudPanel(left,y,370,H-y-8);
            if(town.BuildingStop)
            {
                Label(left,y+4,370,40,town.BuildingHome ? "Raising the shelter" : "Laying the fire",20,true,Gold);
                Inset(new Rect(left+19,y+53,332,12),Walnut);
                Box(new Rect(left+19,y+53,332*town.StopProgress,12),Gold,3);
                if(Button(left+10,y+88,350,"Cancel work")) town.CancelBuilding();
                return;
            }
            if(target is Vector2Int spot) { ConfirmStop(left,y,spot); return; }
            if(runa.Task==Work.Fishing)
            {
                Label(left,y+10,370,36,runa.Status,19,true,Gold);
                Label(left,y+44,370,34,"The catch stays in your pack.",16);
                if(Button(left+10,y+88,350,"Stop fishing")) town.StopFishing();
                return;
            }

            string status=town.HasTarget ? runa.Status :
                town.AtInn ? (town.InnEvening ? "Lantern Inn · The table is open" : "Lantern Inn · A bed for the night") :
                town.InvitationSent ? town.InvitationStatus :
                town.AtPost ? "Signe · The trading post" : town.AtFire ?
                (town.TemporaryFire ? "Campfire · No land claimed" : "Home · A letter from Marta") :
                town.SupperPromised && !town.SupperShared ? "Signe needs one grilled fish" :
                town.HasStop ? "Your fire is waiting" : town.Timber==0 ? "Cut a fir to build another fire or shelter" : "River Meadow";
            bool ready=town.CanArrangePack;
            bool option=town.AtFire && !town.SeekingHome && !town.InvitationSent;
            bool innAction=town.AtInn && !(town.AtFire && !town.InvitationSent) && !town.CanFoundVillage;
            string primary=town.CanFoundVillage ? "Raise hall" : innAction ? "Lantern Inn" :
                town.AtPost ? (town.SupperShared ? "Mill story" : "Signe") :
                option ? "Letter" : town.AtFire ? "Cook" : town.HasStop ? "Walk to camp" :
                town.Timber==0 ? "Cut fir" : null;
            if(toolsOpen)
            {
                Label(left,y+5,370,32,$"Logs {town.Timber}    Fish {town.PersonalFish}    Grain {town.CarriedGrain+town.CampGrain}    Meals {town.GrilledFish+town.Porridge}",15,true,Cream);
                if(Button(left+9,y+142,114,"Back",size:16)) { CloseTrail(); return; }
                if(Button(left+128,y+142,233,"Find Runa",size:16))
                {
                    CloseTrail();
                    FocusResident();
                    return;
                }
            }
            else
            {
                string hint=CareHint;
                Label(left+4,y+3,362,26,string.IsNullOrEmpty(hint) ? status : hint,15,true,Gold);
                Rule(left+15,y+31,340);
                NeedsStrip(left+7,y+35,primary==null ? 278 : 161);
                if(Button(left+292,y+47,69,"Tools",size:16))
                {
                    skyMenu=false;
                    trailPage=TrailPage.Tools;
                    return;
                }
            }
            bool WorkKey(float x,float row,float width,string name,bool enabled)
            {
                if(!toolsOpen && name!=primary) return false;
                bool pressed=toolsOpen ? Button(x,y+row,width,name,name==primary,enabled,15)
                    : Button(left+173,y+47,114,name,true,enabled,15);
                if(pressed)
                {
                    skyMenu=false;
                    trailPage=TrailPage.Walk;
                }
                return pressed;
            }
            bool Key(int i,string name,bool enabled=true) =>
                WorkKey(left+9+i*119,42,114,name,enabled);
            if(!town.HasStop)
            {
                if(Key(0,"Campfire",ready)) ChooseStop(false);
                if(Key(1,"Settle here",ready)) ChooseStop(true);
            }
            else if(town.AtFire)
            {
                if(Key(0,"Cook")) trailPage=TrailPage.Cook;
                if(Key(1,"Sleep")) trailPage=TrailPage.Sleep;
            }
            else
            {
                if(WorkKey(left+9,42,233,"Walk to camp",ready))
                    Notice(town.MoveTo(town.StopX,town.StopZ+1));
            }
            if(Key(2,"Fish",ready) && !town.FishFromShore()) Notice("Walk closer to a riverbank");
            float w=option ? 84 : 114;
            bool Foot(int i,string name,bool enabled=true) =>
                WorkKey(left+9+i*(w+5),92,w,name,enabled);
            if(Foot(0,"Cut fir",ready)) Notice(town.ChopNearestFir());
            if(Foot(1,town.SupperShared ? "Mill story" : "Signe",ready))
            {
                if(town.SupperShared) trailPage=TrailPage.Mill;
                else if(town.AtPost) trailPage=TrailPage.Neighbour;
                else Notice(town.MoveTo(town.PostX,Town.PostZ+1));
            }
            if(town.AtFire && !town.InvitationSent)
            {
                if(Foot(2,"Pack up",town.CanPackCamp) && town.PackCamp()) Notice("Packed for the road");
            }
            else if(town.CanFoundVillage)
            {
                if(Foot(2,"Raise hall")) trailPage=TrailPage.Found;
            }
            else if(innAction)
            {
                if(Foot(2,"Lantern Inn")) ShowInnPage(InnPage.Door);
            }
            if(option && Foot(3,"Letter"))
            {
                town.ReadLetter(Letter.Marta);
                trailPage=TrailPage.Letter;
            }
        }

        void ChooseStop(bool home)
        {
            previewHome=home;
            var w=town.Workers[town.Controlled];
            var cell=new Vector2Int(RoundToInt(w.X),RoundToInt(w.Z)-1);
            framingResident=false;
            world.Focus(cell.x,cell.y);
            PreviewCamp(cell);
        }

        void PreviewCamp(Vector2Int spot)
        {
            steering=false;
            stickInput=Vector2.zero;
            target=spot;
            bool valid=town.CampIssue(spot.x,spot.y)=="";
            siteNotes=valid ? town.SiteNotes(spot.x,spot.y) : "";
            world.GroveGuide(spot.x,spot.y,valid);
        }

        void ConfirmStop(float x,float y,Vector2Int spot)
        {
            string issue=town.CampIssue(spot.x,spot.y);
            if(!town.CanExert) issue="Tap the energy bar to rest first.";
            else if(town.Timber==0) issue="Cut a fir first. You need one log.";
            Label(x,y+3,370,28,previewHome ? "Build a home · 1 log" : "Light a temporary fire · 1 log",19,true,Gold);
            Label(x,y+31,370,24,previewHome ? "A shelter unlocks an invitation to settle." : "Cook or sleep here. Packing leaves no claim.",15);
            Label(x+4,y+56,362,31,issue=="" ? siteNotes : issue,15,true,Cream);
            if(Button(x+9,y+89,138,"Cancel")) CloseTrail();
            if(Button(x+153,y+89,208,previewHome ? "Build shelter" : "Light fire",true,issue=="") &&
                (previewHome ? town.PitchCamp(spot.x,spot.y) : town.LightFire(spot.x,spot.y)))
            {
                CloseTrail();
                world.Focus(spot.x,spot.y);
                zoom=Max(3.2f,2.1f/Aspect);
            }
        }

        void RaiseHall(bool appointMarta)
        {
            if(!town.FoundVillage(appointMarta)) { CloseTrail(); return; }
            float elapsed=age;
            int bearing=world.Bearing;
            bool held=paused;
            StartValley(null,town);
            paused=held;
            age=elapsed;
            nextSave=age+60;
            framingResident=false;
            world.Turn(bearing,true);
            world.Focus(town.HallX,town.HallZ);
            world.Size=zoom=Max(5,2.7f/Aspect);
            if(Save()) Notice(appointMarta ? "Marta will plan the village" : "You plan the village");
        }

        void TrailCard(float x)
        {
            if(trailPage==TrailPage.Mill) { MillCard(x); return; }
            float y=H-244;
            HudPanel(x,y,370,236);
            void Title(string text) => Label(x,y+7,370,30,text,20,true,Gold);
            void Body(string text) => Label(x+15,y+42,340,125,text,17,true,Cream);
            bool Act(string text,bool enabled=true) => Button(x+151,y+180,209,text,true,enabled,16);
            if(Button(x+10,y+180,135,"Back",size:16)) { CloseTrail(); return; }
            switch(trailPage)
            {
                case TrailPage.Sleep:
                    Title("A night by the fire");
                    Body($"Rest until {town.WakeHour:00}:00.\nYour supplies will be here when you wake.");
                    if(Act("Sleep until morning") && town.SleepByFire())
                    {
                        CloseTrail();
                        Notice("Morning in River Meadow");
                    }
                    break;
                case TrailPage.Cook:
                    Title("By the fire");
                    Label(x,y+36,370,30,$"Fresh fish {town.PersonalFish}    Grain {town.CampGrain}    Meals eaten {town.MealsEaten}",16);
                    if(Button(x+10,y+69,172,"Grill fish",true,town.PersonalFish>0,16)) town.CookFish();
                    if(Button(x+188,y+69,172,"Make porridge",true,town.CampGrain>0,16)) town.CookPorridge();
                    if(Button(x+10,y+119,172,"Eat fish · "+town.GrilledFish,false,town.GrilledFish>0,16)) town.EatFish();
                    if(Button(x+188,y+119,172,"Eat porridge · "+town.Porridge,false,town.Porridge>0,16)) town.EatPorridge();
                    Label(x+148,y+180,212,44,"One ingredient per serving",14,true,Cream);
                    break;
                case TrailPage.Letter:
                    Title("A letter from Marta");
                    Body($"Erik and I can bring {Town.PartyGrain} sacks of grain,\n{Town.PartyPlanks} planks, {Town.PartyStone} stone and {Town.PartyLoaves} loaves.\nShall we come?\n\nSending fixes this camp in place.");
                    if(Act("Send for them") && town.InviteSettlers()) CloseTrail();
                    break;
                case TrailPage.Found:
                    Title("Raise the village hall?");
                    Label(x,y+39,370,26,$"Cart · {Town.PartyPlanks} planks, {Town.PartyStone} stone, {Town.PartyLoaves} loaves",16);
                    Label(x,y+64,370,26,"Spend 1 plank. Share grain and raw fish.",16);
                    Label(x,y+92,370,26,"Start work and choose who plans next.",16,true,Gold);
                    if(Button(x+10,y+125,172,"I’ll plan",true,size:16)) RaiseHall(false);
                    else if(Button(x+188,y+125,172,"Appoint Marta",true,size:16)) RaiseHall(true);
                    break;
                case TrailPage.Table:
                    Title("Runa’s supper");
                    Label(x,y+40,370,28,$"Fresh fish in village stores · {town.Fish}",16);
                    if(Button(x+10,y+72,172,"Eat fish · "+town.GrilledFish,false,town.GrilledFish>0,16)) town.EatFish();
                    if(Button(x+188,y+72,172,"Eat porridge · "+town.Porridge,false,town.Porridge>0,16)) town.EatPorridge();
                    if(!town.AtHall)
                    {
                        if(Act("Walk to hall")) { CloseTrail(); Notice(town.MoveTo(town.HomeX,town.HomeZ)); }
                    }
                    else if(Act("Grill 1 shared fish",town.HallReady && town.Fish>0)) town.GrillHallFish();
                    Label(x,y+124,370,34,town.HallReady ? "Grill at the hall gate for yourself or Signe." : "Finish the hall to use its hearth.",15);
                    break;
                case TrailPage.Neighbour:
                    void Signe(string line) => Speech(x,y+10,"Signe",line,height:151);
                    if(town.SupperShared)
                    {
                        Signe("He ate every bite, Runa. Even the tail! Will you take a letter to Father? His mill’s been quiet since the flood.");
                        if(Act("Read the letter")) trailPage=TrailPage.Mill;
                    }
                    else if(!town.SupperPromised)
                    {
                        Signe("He says he’s eaten. His stomach says otherwise. Could you grill him a fish? Try the river east of here.");
                        if(Act("I’ll help") && town.AcceptFavour()) CloseTrail();
                    }
                    else
                    {
                        Signe("One grilled fish will do. I’ll keep him talking while you get the fire going.");
                        if(Act("Share grilled fish",town.GrilledFish>0) && town.ShareSupper()) Notice("Supper shared with Signe");
                    }
                    break;
            }
        }
    }
}
