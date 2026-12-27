namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool hints;
        static string HintsKey => ValleySave.Prefix+"hints";
        string HintCaption => "Hint · "+InvitationStep().title+" ›";

        (string title,string why,string action,Kind? build) InvitationStep()
        {
            if(!town.HallReady) return ("Finish the hall","Finish the hall first. Then you can\nchoose where visitors will gather.","View hall",null);
            if(!town.SquareOpen)
            {
                if(town.SparePlanks==0)
                {
                    if(!town.Sites.Exists(s=>s.Kind==Kind.Woodcutter))
                        return ("Build a woodcutter","The square needs a spare plank.\nStart with logs for the sawmill.","Build · Materials",Kind.Woodcutter);
                    if(!town.Sites.Exists(s=>s.Kind==Kind.Sawmill))
                        return ("Build a sawmill","Turn logs into planks. The square\nneeds one beyond workshop costs.","Build · Materials",Kind.Sawmill);
                    return ("Supply the sawmill","Check workers and log deliveries.\nStore one spare plank for the square.","View sawmill",null);
                }
                return ("Open the village square","Give visitors a meeting place.\nA square costs one spare plank.","Build · Village",Kind.Tavern);
            }
            if(town.Beds<=town.Villagers)
            {
                if(town.Beds+town.PlannedBeds()>town.Villagers)
                    return ("Finish the new beds","A visitor needs a finished bed.\nPlanned homes count once built.","View projects",null);
                return ("Make room for a guest","Keep one bed free after housing\neveryone. A family cottage sleeps four.","Build · Homes",Kind.FamilyCottage);
            }
            int gap=town.VisitorLoafGap;
            if(gap>0) return ("Store food for a guest",Loaves(gap)+" short in village stores.\nFish and other public food count too.","Build · Food",Kind.Fishery);
            if(!town.VisitorWaiting) return ("Wait for dawn","Keep a bed and food in reserve.\nAt dawn, check for a visitor.","Review supplies",null);
            return ("Meet "+town.VisitorName,"Review the household first.\nChoose Welcome to invite them.","Review guest",null);
        }

        void FirstNeighbour(float x,float y,float width)
        {
            var step=InvitationStep();
            Label(x,y,width,40,step.title,19,true,Gold);
            Label(x,y+40,width,60,step.why,16);
            void Row(int index,string name,string status,bool ready)
            {
                float top=y+110+index*48;
                Rule(x+10,top,width-20);
                Label(x+5,top,width*.52f,46,name,16,true);
                Label(x+width*.52f,top,width*.48f,46,status,16,true,ready ? Gold : Cream);
            }
            bool room=town.Beds>town.Villagers;
            int gap=town.VisitorLoafGap;
            Row(0,"Village hall",town.HallReady ? "Ready" : "Building",town.HallReady);
            Row(1,"Village square",town.SquareOpen ? "Open" : "1 spare plank",town.SquareOpen);
            Row(2,"Beds for all",$"{town.Beds} / {town.Villagers+1}",room);
            Row(3,"Public food",gap==0 ? "Ready" : Loaves(gap)+" short",gap==0);
            Row(4,"Visitor",town.VisitorWaiting ? town.VisitorName : "At dawn",town.VisitorWaiting);
            if(Button(x,y+371,90,"Back",size:16)) { Back(); return; }
            if(!Button(x+96,y+371,width-96,step.action,true,size:16)) return;
            if(step.build.HasValue)
            {
                Open(Panel.Construct);
                buildGroup=System.Array.FindIndex(BuildFamilies,f=>System.Array.IndexOf(f.items,step.build)>=0);
            }
            else if(!town.HallReady) SelectSite(0,true);
            else if(!town.SquareOpen) SelectSite(town.Sites.FindIndex(s=>s.Kind==Kind.Sawmill),true);
            else if(!room) ShowProjects(null);
            else
            {
                SelectSite(0,true);
                ExecuteMap(MapCommand.ReviewGuest,0);
            }
        }
    }
}
