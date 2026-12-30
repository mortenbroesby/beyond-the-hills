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

        void WorkplaceHeader(Site s,float x,float top)
        {
            if(s.Enterable) WorkplaceArt(s.Kind,x+20,top,40);
            else
            {
                Outline(new Rect(x,top+3,80,80),FjordInk,Brass,40,2);
                WorkplaceArt(s.Kind,x+4,top+7,72);
            }
            float y=top+94;
            var shift=s.Shift;
            Label(x,y,158,20,"Today at 1×",14,true,Cream);
            Label(x,y+20,158,26,shift.Observed>0 ?
                ActivityName(shift.Last)+" · "+ShiftDuration(shift.Ticks(shift.Last)) : "No record yet",15,true,Gold);
            SiteButton(MapCommand.TraceWork,x+162,y+1,154,BreadStage(s.Kind) ? "Bread chain ›" : "Supply routes ›",size:16);
            Rule(x+4,y+53,308);
        }
    }
}
