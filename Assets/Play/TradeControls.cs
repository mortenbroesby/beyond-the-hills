using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        int foragerCandidate=-1;

        void ForagerPanel(Site hut,float x,float y)
        {
            int ripe=hut.Patches.FindAll(p=>p.Ripe).Count;
            Label(x,y+94,316,46,$"{hut.Patches.Count}/{Town.PatchLimit} bushes · {ripe} ripe · Range 4\n{town.WaitingBaskets(hut)} waiting · {town.Berries} at hall",15,true,Gold);
            if(!hut.Suspended)
            {
                if(!town.CanForage(foragerCandidate)) foragerCandidate=-1;
                void Cycle(int direction)
                {
                    int count=town.Workers.Count;
                    int start=foragerCandidate<0 ? (direction>0?-1:0) : foragerCandidate;
                    for(int i=1;i<=count;i++)
                    {
                        int next=(start+i*direction+count)%count;
                        if(town.CanForage(next)) { foragerCandidate=next; return; }
                    }
                    Notice("No other villager available");
                }
                if(Button(x,y+150,48,"‹")) Cycle(-1);
                if(Button(x+268,y+150,48,"›")) Cycle(1);
                if(Button(x+54,y+150,208,foragerCandidate<0?"Change forager":"Assign "+town.Workers[foragerCandidate].Name,true))
                {
                    if(foragerCandidate<0) Cycle(1);
                    else if(town.AssignForager(site,foragerCandidate)) foragerCandidate=-1;
                }
            }
            if(Button(x,y+200,155,hut.Suspended?"Resume":"Suspend")) town.Suspend(site);
            if(Button(x+161,y+200,155,"Demolish")) Open(Panel.Remove);
        }

        int furnitureTarget;
        bool plantBirch;

        bool GroveAllowed() => target.HasValue && town.CanSetGrove(site,target.Value.x,target.Value.y);

        void GroveControls(float x,float y)
        {
            bool valid=GroveAllowed();
            StonePanel(new Rect(x,y-66,370,122));
            Label(x,y-62,370,28,plantBirch?"Birch · Fast growth · 1 log":"Fir · Slower growth · 2 logs",18,true,Gold);
            Label(x,y-34,370,31,valid?"3 × 3 grove · One seed per tree":"Tap dry ground 3–7 tiles from the lodge",16);
            if(Button(x+6,y+4,209,"Plant here",true,valid)) ConfirmTool();
            if(Button(x+221,y+4,143,"Cancel")) Map();
        }

        void TradeControls(Site s,float x,float y)
        {
            if(s.Kind==Kind.Carpenter)
            {
                var options=town.Sites.FindAll(town.NeedsFurniture);
                int n=options.Count;
                if(n>0)
                {
                    if(Button(x,y+94,44,"‹",false,n>1)) furnitureTarget=(furnitureTarget+n-1)%n;
                    if(Button(x+272,y+94,44,"›",false,n>1)) furnitureTarget=(furnitureTarget+1)%n;
                    var dest=options[furnitureTarget%n];
                    int index=town.Sites.IndexOf(dest);
                    Label(x+46,y+94,224,44,BuildingName(dest.Kind)+" "+(index+1),18,true,Gold);
                    string issue=town.FurnitureIssue(site);
                    if(Button(x,y+150,316,issue==""?"Table and seats · 1 plank":issue,true,issue==""))
                        town.OrderFurniture(site,index);
                }
                else
                {
                    Label(x,y+94,316,46,"Furnished cottages · "+town.FurnishedHomes,17,true,Gold);
                    Label(x,y+148,316,44,"Needs an unfurnished cottage or tavern",15);
                }
            }
            if(s.Kind==Kind.HaulingPost)
            {
                if(Button(x,y+94,48,"−",false,town.Haulers>0)) town.Haulers--;
                Label(x+48,y+94,220,44,$"Dedicated haulers · {Min(town.Haulers,town.HaulerLimit)}",17,true,Gold);
                if(Button(x+268,y+94,48,"+",false,town.Haulers<town.HaulerLimit)) town.Haulers++;
                if(Button(x,y+150,155,"Mill runs",!s.SupplyHall,!s.Suspended)) s.SupplyHall=false;
                if(Button(x+161,y+150,155,"Hall first",s.SupplyHall,!s.Suspended)) s.SupplyHall=true;
            }
            if(s.Kind==Kind.Tavern)
            {
                Label(x,y+94,316,46,$"Gatherings {s.Gatherings} · Spare loaves {Max(0,town.Available(Good.Bread)-town.SupperCost)}",17,true,Gold);
                string issue=town.GatheringIssue(site);
                int shop=town.Sites.FindIndex(b=>b.Kind==Kind.Carpenter && b.Complete && !b.Suspended);
                if(!s.Furnished && shop>0)
                {
                    if(Button(x,y+150,316,"Visit carpenter",true)) SelectSite(shop,true);
                }
                else if(Button(x,y+150,316,issue==""?"Invite two · 1 loaf":issue,true,issue=="")) town.Invite(site);
            }
            if(s.Kind==Kind.Forester)
            {
                Label(x,y+94,316,46,s.GroveSet ? (s.Birch?"Birch":"Fir")+$" · {town.GroveCount(s)} trees · {town.FirSeeds} seeds" :
                    "Choose a tree, then mark a grove",16,true,Gold);
                bool birch=Button(x+161,y+150,155,"Birch grove",s.GroveSet && s.Birch,!s.Suspended);
                if(Button(x,y+150,155,"Fir grove",s.GroveSet && !s.Birch,!s.Suspended) || birch)
                {
                    plantBirch=birch;
                    tool=Tool.Grove;
                    target=null;
                    world.Focus(s.X,s.Z);
                    zoom=Max(zoom,narrow?13:8);
                }
            }
            if(Button(x,y+200,155,s.Suspended?"Resume":"Suspend")) town.Suspend(site);
            if(Button(x+161,y+200,155,"Demolish")) Open(Panel.Remove);
        }
    }
}
