using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static string CoinCount(int coins) => coins==1 ? "1 coin" : coins+" coins";

        string CareHint => town.KitchenTicks>0 ? $"Kitchen shift · {(town.KitchenTicks+19)/20}s left" :
                town.Beacon==BeaconJob.Agreed && town.AtPost ? "Runa’s day · Hang the lamp" : town.CareWarning;

        sealed class HealthDrop : VisualElement
        {
            public HealthDrop()
            {
                generateVisualContent+=context=>
                {
                    var pen=context.painter2D;
                    pen.fillColor=new Color32(246,102,90,255);
                    pen.BeginPath();
                    pen.MoveTo(new Vector2(10,1));
                    pen.BezierCurveTo(new Vector2(8,5),new Vector2(3,9),new Vector2(3,13));
                    pen.BezierCurveTo(new Vector2(3,21),new Vector2(17,21),new Vector2(17,13));
                    pen.BezierCurveTo(new Vector2(17,9),new Vector2(12,5),new Vector2(10,1));
                    pen.Fill();
                    pen.strokeColor=Cream;
                    pen.lineWidth=1.5f;
                    pen.BeginPath();
                    pen.MoveTo(new Vector2(6,12));
                    pen.QuadraticCurveTo(new Vector2(6,15),new Vector2(8,16));
                    pen.Stroke();
                };
            }
        }

        sealed class EnergyBolt : VisualElement
        {
            public EnergyBolt()
            {
                generateVisualContent+=context=>
                {
                    var pen=context.painter2D;
                    pen.fillColor=new Color32(145,232,189,255);
                    pen.BeginPath();
                    pen.MoveTo(new Vector2(10,1));
                    pen.LineTo(new Vector2(17,1));
                    pen.LineTo(new Vector2(11,8));
                    pen.LineTo(new Vector2(17,8));
                    pen.LineTo(new Vector2(5,20));
                    pen.LineTo(new Vector2(8,12));
                    pen.LineTo(new Vector2(3,12));
                    pen.ClosePath();
                    pen.Fill();
                };
            }
        }

        void NeedsStrip(float x,float y,float stackedWidth=0)
        {
            bool stacked=stackedWidth>0;
            if(!stacked) HudPanel(x,y,244,49);
            void Gauge(int i,int value,Color colour)
            {
                float left=stacked ? x+3 : x+8+i*78;
                float top=stacked ? y+2+i*21 : y+14;
                var icon=new Rect(left,top,20,20);
                if(i==0) Visual<HealthDrop>(icon);
                else if(i==1) Icon(left-2,top-2,24,(int)Good.Bread-1);
                else Visual<EnergyBolt>(icon);
                float span=stacked ? stackedWidth-36 : 47;
                Box(new Rect(left+25,top+4,span+2,12),Ink,6);
                Box(new Rect(left+26,top+5,span,10),Moss,5);
                if(value>0) Box(new Rect(left+26,top+5,span*value/100,10),colour,5);
            }
            Gauge(0,town.Health,new Color32(224,116,94,255));
            Gauge(1,town.Hunger,Gold);
            Gauge(2,town.Energy,new Color32(119,202,162,255));
            if(ActionAt(stacked ? new Rect(x,y,stackedWidth,66) : new Rect(x,y,244,49),"Runa’s day")) ShowInnPage(InnPage.Care);
            if(stacked) return;
            string hint=CareHint;
            if(!string.IsNullOrEmpty(hint))
            {
                HudPanel(x,y+51,244,43);
                Label(x+3,y+51,238,42,hint,14,true,Gold);
            }
        }

        void LanternLife(float x,float y)
        {
            void Title(string text) => Label(x+4,y+6,362,31,text,20,true,Gold);
            void Lines(string text) => Label(x+10,y+39,350,79,text,16,true,Cream);
            void Note(string text) => Label(x+6,y+113,358,37,text,15,true,Gold);
            bool Key(int row,string text,bool ready=true) => Button(x+10,y+154+row*50,350,text,row==0,ready,16);
            bool Half(int row,int side,string text,bool ready=true) =>
                Button(x+10+side*178,y+119+row*49,172,text,false,ready,15);
            bool holding=town.KitchenTicks>0;
            switch(innPage)
            {
                case InnPage.Care:
                    Title($"Runa’s day    ·    {CoinCount(town.Purse)}");
                    Lines($"Health {town.Health}    Hunger {town.Hunger}    Energy {town.Energy}\n"+
                        (town.RunaSheltered ? "Sheltered" : "Treat at a fire, hall or inn")+" · "+town.Mode+"\n"+
                        (holding ? "Walk away to abandon the shift" : town.HallReady ? "Spare fish · Keep 1 per villager first" : string.IsNullOrEmpty(town.CareNotice) ? town.CareWarning : town.CareNotice));
                    if(town.FoundedVillage && town.HallReady &&
                        Button(x+10,y+216,172,town.ShareSurplusFish ? "Stop fish sharing" : "Allow spare fish",town.ShareSurplusFish,true,15))
                        town.ToggleFishShare();
                    if(Half(0,0,$"Oatcake · {town.Snacks} left",!holding && town.CanSnack)) town.EatSnack();
                    if(Half(0,1,"Rest · 5s",!holding && town.CanRest) && town.RestRuna()) CloseTrail();
                    if(Half(1,0,"Treat · 5s",!holding && town.CanTreat) && town.TreatRuna()) CloseTrail();
                    if(Half(1,1,"Lantern Inn",!holding)) innPage=InnPage.Door;
                    if(!town.HallReady && Half(2,0,town.GrilledFish>0 ? "Grilled fish · "+town.GrilledFish : "Porridge · "+town.Porridge,
                        !holding && town.GrilledFish+town.Porridge>0 && town.CanArrangePack))
                    {
                        if(town.GrilledFish>0) town.EatFish();
                        else town.EatPorridge();
                    }
                    if(Half(2,1,town.Beacon==BeaconJob.None ? "Rumours" : "The river lamp",!holding)) innPage=InnPage.Beacon;
                    break;
                case InnPage.Kitchen:
                    Title($"Edda’s kitchen    ·    {CoinCount(town.Purse)}");
                    Lines($"Hot stew · {town.StewLeft} portions left today\nHunger {town.Hunger}    Energy {town.Energy}\n"+
                        (holding ? "Finish the shift outside this menu." : town.KitchenDay==town.Day ? "Shift paid. Come back tomorrow." :
                        !town.CanExert ? "Rest before working." : "Stay here until paid. Walking cancels."));
                    if(Half(0,0,$"Stew · {CoinCount(town.StewPrice)}",!holding && town.Purse>=town.StewPrice && town.StewLeft>0)) town.BuyStew(false);
                    if(Half(0,1,"Trade grilled fish",!holding && town.GrilledFish>0 && town.StewLeft>0)) town.BuyStew(true);
                    if(Key(1,$"Cook · {(town.SlowWork ? 12 : 6)}s for {town.KitchenPay} coins",town.CanWorkKitchen && !paused) && town.StartKitchen())
                        CloseTrail();
                    break;
                case InnPage.Guest:
                    GuestSeat(x,y);
                    break;
                case InnPage.Edda:
                    Speech(x,y+8,"Edda",town.Welcome==InnWelcome.Supper ? "A hot bowl for one coin. Nobody walks away hungry now." :
                        town.Welcome==InnWelcome.Wages ? "Four coins a shift. My helpers can finally save a little." :
                        town.EddaFriend ? "You’ve been a good friend. Can I ask your advice about the kitchen?" :
                        town.EddaDay==town.Day ? "My father grilled fish on a stick. I still love the crisp, smoky edges." :
                        "That smell from the fire takes me right back to the riverbank.");
                    Note((town.EddaFriend ? "Friends" : "Getting acquainted")+$" · {town.EddaDays} days talking");
                    if(Key(0,"Ask about the river",town.EddaDay!=town.Day)) town.AskEdda();
                    if(town.EddaFriend)
                    {
                        if(town.Welcome==InnWelcome.Undecided && Key(1,"Listen to Edda’s plans")) innPage=InnPage.Welcome;
                    }
                    else if(Key(1,"Give a grilled fish",town.EddaDay==town.Day && town.GrilledFish>0)) town.OfferEddaFish();
                    break;
                case InnPage.Welcome:
                    Speech(x,y+8,"Edda","I can pay the cooks more or make supper cheaper. Which would you choose?");
                    Note("Your choice sets the new price for good.");
                    if(Key(0,"Stew costs 1 coin instead of 2") && town.ChooseWelcome(false) ||
                       Key(1,"Pay 4 coins per shift instead of 3") && town.ChooseWelcome(true)) innPage=InnPage.Edda;
                    break;
                case InnPage.Beacon:
                    Title("The river lamp");
                    Lines(town.Beacon switch
                    {
                        BeaconJob.None => "A merchant lost the path in the fog.\nHang his lamp at Signe’s trading post.\nEdda will pay 5 coins on your return.",
                        BeaconJob.Agreed => "The merchant gave you a brass lamp.\nHang it at Signe’s door, then return\nto Edda for 5 coins.",
                        BeaconJob.Lit => "A light shines at the trading post.\nEdda has your 5 coins.",
                        _ => "The merchant found his way back.\nYour lamp still burns at Signe’s door.\nReward collected."
                    });
                    if(town.Beacon==BeaconJob.None)
                    {
                        if(town.AtTable) { if(Key(0,"Accept the merchant’s lamp")) town.AcceptBeacon(); }
                        else if(Key(0,"Meet the merchant at the evening table")) innPage=InnPage.Door;
                    }
                    else if(town.Beacon==BeaconJob.Agreed)
                    {
                        if(town.AtPost) { if(Key(0,"Hang the lamp") && town.LightBeacon()) world.Refresh(0,true); }
                        else if(Key(0,"Walk to Signe",town.CanArrangePack)) WalkFromLetter(town.PostX,Town.PostZ+1);
                    }
                    else if(town.Beacon==BeaconJob.Lit)
                    {
                        if(town.AtInn) { if(Key(0,"Collect 5 coins")) town.ClaimBeacon(); }
                        else if(Key(0,"Return to Edda",town.CanArrangePack)) WalkFromLetter(town.InnX,town.InnZ+1);
                    }
                    break;
            }
        }

        int inviteIndex;
        void GuestSeat(float x,float y)
        {
            if(town.SeatedGuest is Worker guest)
            {
                bool spoken=guest.InnTalkDay==town.Day;
                Speech(x,y+8,guest.Name,spoken ? town.GuestReply : "Come sit a while, Runa.",world.ResidentPortrait(guest.Face));
                Label(x,y+111,370,38,$"Evenings together · {guest.InnTalks}",16,true,Gold);
                if(Button(x+10,y+152,350,spoken ? "Already talked tonight" : "Sit with "+guest.Name,true,!spoken,16))
                    town.TalkToGuest();
                if(Button(x+10,y+202,350,"Back to table",size:16)) innPage=InnPage.Table;
                return;
            }
            if(town.InnGuest is Worker walker)
            {
                Label(x+10,y+15,350,110,walker.Name+" is walking to the Lantern.\nWait here or follow along.",17,true,Gold);
                if(Button(x+10,y+152,350,"Wait for company · Time passes",true,!paused,16))
                {
                    for(int i=0;i<800 && town.InnEvening && town.InnGuest==walker && town.SeatedGuest==null;i++)
                        town.Tick(.05f);
                    world.Refresh(0,true);
                    if(!town.AtTable) innPage=InnPage.Door;
                }
                if(Button(x+10,y+202,350,"Follow "+walker.Name,size:16))
                {
                    SelectWorker(town.Workers.IndexOf(walker));
                    zoom=PersonalZoom;
                }
                return;
            }
            if(!town.NeighboursOpen || town.InnGuestDay==town.Day)
            {
                Speech(x,y+8,"Edda",town.NeighboursOpen ? "Your friend went home. Shall we play a round?" :
                    "You can invite a neighbour once the hall is open. Until then, pull up a chair with me.");
                if(Button(x+10,y+164,350,"Talk to Edda",size:16)) innPage=InnPage.Edda;
                return;
            }
            inviteIndex%=town.Adults;
            var w=town.Workers[inviteIndex];
            string issue=town.InnInviteIssue(w);
            Speech(x,y+8,"Edda",issue ?? $"There's room for {w.Name}. Shall I save the seat?");
            if(Button(x+10,y+152,350,"Invite "+w.Name,true,issue==null,16)) town.InviteToInn(w);
            if(Button(x+10,y+202,350,"Next neighbour",size:16)) inviteIndex++;
        }
    }
}
