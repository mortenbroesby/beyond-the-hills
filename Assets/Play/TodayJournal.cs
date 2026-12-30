using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool requestFromToday;

        // Draw above the list, outside its gesture viewport. No stored quest or second simulation clock.
        bool TodayOpportunity(Rect page)
        {
            float x=page.x+13,y=page.y+7,w=page.width-26,half=(w-6)/2;
            void Note(string title,string details)
            {
                Label(x,y,w,26,title,18,true,Pen,titleFont);
                Label(x,y+25,w,42,details,15,false,Sepia);
                Box(new Rect(x,y+120,w,1),JournalBrass,0);
            }
            bool Inspect(int column,string text) => MailButton(x+column*(half+6),y+69,half,text,column==0,size:15);
            bool Locate(int gx,int gz)
            {
                if(!Inspect(0,"Show on map")) return false;
                CloseTrail();
                Deselect();
                framingResident=false;
                world.Focus(gx,gz);
                return true;
            }

            // The request board decides whether a request exists and whether stock is spare.
            if(town.Request!=Favour.None && town.Reply==Answer.Waiting)
            {
                bool roof=town.Request==Favour.Roof;
                string stock=town.CanHelp(town.Request,Answer.First) ? (roof ? "Board ready" : "Remedy ready") :
                    town.CanHelp(town.Request,Answer.Second) ? (roof ? "Seed ready" : "Root ready") : "None spare";
                string deadline=town.Day==(roof ? 5 : 10) ? "Ends today" : "Ends tomorrow";
                Note(roof ? "Nils · A leaking roof" : "Signe · An injured traveller",
                    (roof ? "Hall · 1 board or 1 fir seed" : "Hall · 1 remedy or 1 root")+$"\n{stock} · {deadline}");
                if(Locate(town.HallX,town.HallZ)) return true;
                if(!Inspect(1,"See request")) return false;
                Open(Panel.Requests);
                return true;
            }

            if(Personal && town.GuidingHero && town.MillRounds)
            {
                Note("Mill rounds",MillLeg());
                var pack=town.Workers[town.Controlled];
                bool mill=town.GrindingTicks>0 || (pack.Count(Good.Grain)>0 && pack.Count(Good.Flour)==0);
                if(Locate(mill ? town.MillX : town.HallX,mill ? town.MillZ : town.HallZ)) return true;
                if(!Inspect(1,"Mill rounds")) return false;
                Open(Panel.PersonalMeals);
                trailPage=TrailPage.Mill;
                return true;
            }

            if(!Personal)
            {
                int index=town.Sites.FindIndex(s=>!s.Complete && !s.Suspended && !s.PersonalHome);
                if(index>=0)
                {
                    var work=town.Sites[index];
                    var cost=new BuildingCost(work.Kind);
                    string supplies=cost.Planks>0 ? $"Boards {work.Planks}/{cost.Planks}" : "";
                    if(cost.Stone>0) supplies+=(supplies.Length>0 ? " · " : "")+$"Stone {work.Stones}/{cost.Stone}";
                    Note($"{BuildingName(work.Kind)} · {Mathf.FloorToInt(work.Progress*100)}%",
                        $"{(work.Clearing ? "Clearing the site" : work.Status)}\n{supplies}");
                    if(Locate(work.X,work.Z)) return true;
                    if(!Inspect(1,"View site")) return false;
                    CloseTrail();
                    SelectSite(index,true);
                    return true;
                }
            }

            if(town.VillageStart && town.Day==1 && !town.SupperPromised && !town.HasLetter(Letter.Edda))
            {
                Note("The Lantern Inn","Explore the river on the way.\nMeet the neighbours at 18:00.");
                if(Locate(town.InnX,town.InnZ)) return true;
                if(!Inspect(1,"Browse fish")) return false;
                ShowInnPage(InnPage.Angling);
                return true;
            }

            if(Personal && !town.SupperShared && town.HasLetter(Letter.Signe))
            {
                // Founding transfers the catch to village stores. Only a ready hall has a hearth.
                bool hall=town.FoundedVillage && town.Fish>0 && town.GrilledFish==0;
                bool camp=town.HasStop && town.PersonalFish>0 && town.GrilledFish==0;
                string progress=town.GrilledFish>0 ? "Ready to bring to Signe" :
                    hall ? (town.HallReady ? $"Hall · {town.Fish} fresh fish to grill" : "The hall hearth is unfinished") :
                    camp ? "Grill your catch at camp" : town.PersonalFish>0 ? "Build a fire to grill your catch" : "Catch a fish in the river";
                Note("Signe · A traveller’s supper","Trading post · 1 grilled fish\n"+progress);
                if(hall ? Locate(town.HallX,town.HallZ) : camp ? Locate(town.StopX,town.StopZ) : Locate(town.PostX,Town.PostZ)) return true;
                if(town.SoloJourney && !town.InvitationSent && !town.HasStop && town.CanArrangePack && town.Timber>0)
                {
                    if(!Inspect(1,"Preview fire")) return false;
                    CloseTrail();
                    ChooseStop(false);
                }
                else if(hall && town.HallReady && town.CanArrangePack)
                {
                    if(!Inspect(1,"Hall hearth")) return false;
                    Open(Panel.PersonalMeals);
                    trailPage=TrailPage.Table;
                }
                else if(camp && !town.NearFire && town.CanArrangePack && !town.InvitationSent)
                {
                    if(!Inspect(1,"Walk to camp")) return false;
                    WalkFromLetter(town.StopX,town.StopZ+1);
                }
                else if(town.AtFire && !town.InvitationSent)
                {
                    if(!Inspect(1,"See recipes")) return false;
                    CloseTrail();
                    trailPage=TrailPage.Cook;
                }
                else
                {
                    if(!Inspect(1,"Read letter")) return false;
                    ReadFrom(Letter.Signe,InnPage.Journal);
                }
                return true;
            }

            if(town.HasLetter(Letter.Edda) && town.DayTick<Town.NightTick && town.VisitDay!=town.Day)
            {
                Note("Edda · The Lantern Inn","Stories and games · 18:00–22:00\n"+
                    (town.InvitedDay==town.Day ? "Your seat is saved" : "Free to join tonight"));
                if(Locate(town.InnX,town.InnZ)) return true;
                if(!Inspect(1,"Read letter")) return false;
                ReadFrom(Letter.Edda,InnPage.Journal);
                return true;
            }

            Note("The valley is yours","No plans for tonight.\nExplore or browse your letters.");
            if(Inspect(0,"Browse fish")) ShowInnPage(InnPage.Angling);
            else if(Inspect(1,"See market")) ShowInnPage(InnPage.Market);
            else return false;
            return true;
        }
    }
}
