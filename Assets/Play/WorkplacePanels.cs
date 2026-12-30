using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Texture2D workplaceArt;
        bool chainFromSite;

        static bool ReportsWork(Site s) => s!=null && s.Complete && (s.HasOrders || Town.Furnace(s.Kind));
        static bool BreadStage(Kind kind) => kind is Kind.Farm or Kind.Windmill or Kind.Bakery;

        void ChooseStage(Kind kind,Site target)
        {
            compareShifts=false;
            chainKind=kind;
            chainSite=0;
            if(target==null) return;
            foreach(var other in town.Sites)
            {
                if(other==target) break;
                if(other.Kind==kind) chainSite++;
            }
        }

        void OpenWorkplaceReport(Site target)
        {
            Open(BreadStage(target.Kind) ? Panel.Chain : Panel.Supplies);
            ChooseStage(target.Kind,target);
            chainFromSite=true;
        }

        void WorkplaceArt(Kind kind,float x,float y,float size)
        {
            int index=kind switch {
                Kind.Farm=>0, Kind.Windmill=>1, Kind.Bakery=>2, Kind.Woodcutter=>3,
                Kind.Sawmill=>4, Kind.Quarry=>5, Kind.Kiln=>6, Kind.Blacksmith=>7,
                _=>throw new System.ArgumentOutOfRangeException(nameof(kind))
            };
            if(!workplaceArt) workplaceArt=Resources.Load<Texture2D>("WorkplaceArt");
            float w=workplaceArt.width/4f,h=workplaceArt.height/2f;
            Sprite(new Rect(x,y,size,size),workplaceArt,new Rect(index%4*w+2,index/4*h+2,w-4,h-4));
        }

        bool WorkplaceOpen => !Personal && follow<0 && ReportsWork(SelectedSite) && !editingOrders && !editingField &&
            !staffingFarm && !staffingWorkshop && builderPosition==0 && crewSlot==0 && !motorPage;

        void WorkplaceHeader(Site s,float x,float top,int inside)
        {
            float centre=top+inside/2;
            Outline(new Rect(x-2,centre+1,84,84),FjordInk,Brass,42,2);
            WorkplaceArt(s.Kind,x,centre+3,80);
            float y=top+94+inside;
            var shift=s.Shift;
            Box(new Rect(x+139,y+2,1,42),Brass,0);
            Label(x,y,136,20,"Today at 1×",16,true,Cream,titleFont);
            Label(x,y+20,136,26,shift.Observed>0 ?
                ActivityName(shift.Last)+" · "+ShiftDuration(shift.Ticks(shift.Last)) : "No record yet",15,true,Gold,titleFont);
            SiteButton(MapCommand.TraceWork,x+146,y+1,170,BreadStage(s.Kind) ? "Bread chain ›" : "Supply routes ›",size:16);
            Rule(x+4,y+53,308);
        }
    }
}
