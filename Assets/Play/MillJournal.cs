using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void MillCard(float x)
        {
            float y=H-287;
            HudPanel(x,y,370,279);
            var pack=town.Workers[town.Controlled];
            bool ready=town.CanArrangePack && !town.BuildingStop;
            void Story(string title,string body)
            {
                BookHeading(new Rect(x+10,y+6,350,34),BookScene.Village,title);
                Label(x+10,y+41,350,73,body,16,true,Cream);
            }
            bool Key(int row,string text,bool enabled=true) =>
                Button(x+10,y+118+row*50,350,text,true,enabled && ready,16);
            void Walk(int dx,int dz)
            {
                CloseTrail();
                framingResident=true;
                Notice(town.MoveTo(dx,dz));
            }
            void VisitMill()
            {
                if(Key(0,"Walk to the mill")) Walk(town.MillX,town.MillZ+1);
            }
            void VisitSigne(int row)
            {
                if(Key(row,"Walk to Signe")) Walk(town.PostX,Town.PostZ+1);
            }
            if(Button(x+10,y+221,96,"Back",size:16)) { CloseTrail(); return; }
            Label(x+108,y+221,253,44,$"Logs {pack.Count(Good.Log)}    Grain {pack.Count(Good.Grain)}    Flour {pack.Count(Good.Flour)}",15,true,Cream);

            switch(town.Mill)
            {
                case MillStage.Quiet:
                    if(!town.SupperShared)
                    {
                        Story("Nils’s mill","Nils keeps glancing towards the road.\nPerhaps his daughter Signe knows why.\nAsk about supper at the trading post.");
                        if(!town.AtMill) VisitMill();
                        if(!town.AtPost) VisitSigne(town.AtMill ? 0 : 1);
                        else if(Key(1,"Talk to Signe")) trailPage=TrailPage.Neighbour;
                    }
                    else
                    {
                        Speech(x,y+8,"Signe","Father, I still wake before dawn, expecting to hear your wheel. Let me help.");
                        if(!town.AtPost) VisitSigne(0);
                        else if(Key(0,"Take the letter")) town.TakeMillLetter();
                    }
                    break;
                case MillStage.Letter:
                    Story("Nils’s mill","Deliver Signe’s letter to her father.\nLook for the turf roof by the river.\nThe flood took its wheel.");
                    if(!town.AtMill) VisitMill();
                    else if(Key(0,"Give Nils the letter")) town.DeliverMillLetter();
                    break;
                case MillStage.Search:
                    Speech(x,y+8,"Nils","Look south along this bank. The iron hub is in the mud among the broken spokes.");
                    if(!town.AtHub)
                    {
                        if(Key(0,"Follow the river")) Walk(town.PartX-1,town.PartZ);
                    }
                    else if(Key(0,"Lift the hub")) town.RecoverHub();
                    break;
                case MillStage.Hub:
                    Story("A new wheel","Bring the iron hub and one log to Nils.\nThe log will make a new rim.\nKeep another if you still need a shelter.");
                    if(!town.AtMill) VisitMill();
                    else if(Key(0,"Fit the wheel · 1 log",pack.Count(Good.Log)>0)) town.RepairMill();
                    var yard=town.Sites.Find(s=>s.Kind==Kind.Woodcutter && s.Complete && s.Logs>0);
                    if(yard!=null && pack.Count(Good.Log)==0)
                    {
                        if(Button(x+10,y+168,142,"Cut a fir",false,ready,16))
                        {
                            CloseTrail();
                            Notice(town.ChopNearestFir());
                        }
                        else if(town.AtGate(yard))
                        {
                            if(Button(x+158,y+168,202,"Take 1 yard log",true,pack.Room(Good.Log)>0,16))
                                town.TakeLog(yard);
                        }
                        else if(Button(x+158,y+168,202,"Walk to woodcutter",true,ready,16))
                            Walk(yard.GateX,yard.GateZ);
                    }
                    else if(Key(1,"Cut a fir")) { CloseTrail(); Notice(town.ChopNearestFir()); }
                    break;
                default:
                    bool room=pack.Room(Good.Flour)>0;
                    if(town.AtMill)
                    {
                        string note=!room && (!town.MillGift || town.FlourReady) ? "Make room in your pack for flour." :
                            !town.MillGift ? "“The first sack is yours, Runa.”" :
                            !town.HallReady ? "Come back when your hall is ready." :
                            town.Mill!=MillStage.Partner ? "“Bring grain and I’ll grind it for your village.”" :
                            town.FlourReady ? "Your flour is ready to carry home." :
                            town.GrindingTicks>1 ? "Your grain is between the stones." : "One grain from your pack makes one flour.";
                        Speech(x,y+8,"Nils",note.Trim('“','”')+(town.MillNews ? "" : " Give Signe my news."));
                        if(!town.MillGift)
                        {
                            if(Key(0,"Take the first sack",room)) town.TakeMillGift();
                        }
                        else if(town.HallReady && town.Mill!=MillStage.Partner)
                        {
                            if(Key(0,"Agree to mill grain")) town.AgreeToMill();
                        }
                        else if(town.FlourReady)
                        {
                            if(Key(0,"Collect flour",room)) town.CollectFlour();
                        }
                        else if(town.Mill==MillStage.Partner &&
                            Key(0,town.GrindingTicks>0 ? "Grinding…" : "Grind 1 grain · 8 seconds",
                                town.GrindingTicks==0 && pack.Count(Good.Grain)>0) && town.StartGrinding())
                        {
                            CloseTrail();
                            Notice("The stones are turning");
                            return;
                        }
                    }
                    else
                    {
                        if(town.AtPost && town.MillNews)
                            Speech(x,y+8,"Signe","I heard the wheel, Runa. First time since the flood I slept through the bell.");
                        else Story("The wheel turns again",
                            town.FlourReady ? "Nils has a sack of flour waiting for you." :
                            !town.MillGift ? "Visit Nils to collect your first sack of flour." :
                            town.GrindingTicks>0 ? "Nils is grinding your grain." :
                            !town.HallReady ? "Come back to Nils with a working hall." :
                            town.Mill!=MillStage.Partner ? "Make an agreement with Nils at the mill." :
                            "Take grain from the hall to the mill.\nCarry the flour back for your bakers.");
                        VisitMill();
                    }
                    if(town.AtPost && !town.MillNews)
                    {
                        if(Key(1,"Tell Signe")) town.TellSigne();
                    }
                    else if(town.AtHall && town.HallReady)
                    {
                        bool deposit=pack.Count(Good.Flour)>0;
                        Good good=deposit ? Good.Flour : Good.Grain;
                        if(Key(1,deposit ? "Store 1 flour" : "Pack 1 grain",town.CanTransfer(good,!deposit)))
                            town.Transfer(good,!deposit);
                    }
                    else if(town.HallReady && !town.MillNews)
                    {
                        if(Button(x+10,y+168,172,"Walk to Signe",true,ready,16)) Walk(town.PostX,Town.PostZ+1);
                        else if(Button(x+188,y+168,172,"Walk to hall",true,ready,16)) Walk(town.HomeX,town.HomeZ);
                    }
                    else if(town.HallReady)
                    {
                        if(Key(1,"Walk to hall")) Walk(town.HomeX,town.HomeZ);
                    }
                    else if(!town.AtPost) VisitSigne(1);
                    break;
            }
        }
    }
}
