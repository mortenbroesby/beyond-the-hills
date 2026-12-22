using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static string HallStep(int stage) => stage switch { 0=>"Footings", 1=>"Frame", _=>"Opening" };

        string HallForecast(Good export)
        {
            var balance=town.HallBalance(export);
            string need=balance.Planks<0 ? $"{-balance.Planks} planks" : "";
            if(balance.Stone<0) need+=(need=="" ? "" : " + ")+$"{-balance.Stone} stone";
            return HallStep(town.HallStage)+" · "+(need=="" ? "Timber and stone covered" : "Short "+need);
        }

        void StaveHall(float x,float y,float width)
        {
            int stage=town.HallStage;
            Picture(new Rect(x+5,y,100,96),world.BuildPortrait(Kind.Hall));
            Label(x+105,y+5,width-110,26,$"{town.CurrentSeason}   ·   Stage {stage}/3",17,true,Gold);
            Label(x+105,y+31,width-110,54,"Warm, happy workers save\n5% more time after opening",15);
            void Step(int index,int day)
            {
                float row=y+95+index*49;
                var cost=Town.HallCost(index);
                bool next=stage==index;
                if(next) Inset(new Rect(x+3,row,width-6,47),Pine);
                Label(x+3,row,width*.34f,46,HallStep(index),16,true,next ? Gold : Cream);
                string need=$"{cost.Planks} planks · {cost.Stone} stone";
                if(index==2) need+=$"\n{Town.OpeningBiscuits} biscuits";
                Label(x+width*.35f,row,width*.64f,46,day>0 ? $"Built on day {day}" : need,15,true,day>0 ? Gold : Cream);
            }
            Step(0,town.FootingDay);
            Step(1,town.FrameDay);
            Step(2,town.OpeningDay);
            Rule(x,y+249,width);
            if(stage==3)
            {
                Label(x,y+260,width,32,"Great Stave Hall complete",20,true,Gold);
                Label(x,y+293,width,64,town.BellDay==0 ? "Bring Runa to the hall to ring the bell.\nSave another 5% until dawn." :
                    town.BellDay==town.Day ? "The opening bell rings across the valley.\n10% saved until dawn, then 5%." :
                    $"Runa rang the bell on day {town.BellDay}.\nThe hall still saves 5% on work.",16);
                if(Button(x+5,y+369,width-10,"View hall",true)) SelectSite(0,true);
                return;
            }
            var left=town.Projects().Left;
            Label(x,y+255,width,26,$"Spare   ·   {Mathf.Max(0,left.Planks)} {(left.Planks==1 ? "plank" : "planks")}   ·   {Mathf.Max(0,left.Stone)} stone",16,true);
            Label(x,y+281,width,26,$"{town.StoredSuppers} suppers stored   ·   {town.Available(Good.Biscuit)} biscuits",15);
            string issue=town.HallIssue();
            string hint=issue=="" ? "Pay now from stores · One stage per season" : issue;
            bool needsCraft=town.HallReady && town.RiverCraft==RegionalCraft.None;
            if(needsCraft) hint=town.Learned(Study.Rivercraft) ? RiverTip() : "River crafts unlock trade and hall plans\n"+RiverTip();
            var balance=town.HallBalance();
            int? limited=town.HallTargetSite();
            if(limited is int index)
            {
                var supplier=town.Sites[index];
                hint+=$"\n{SiteName(supplier)} · Target of {supplier.StockTarget} met";
            }
            else if(!town.PickupWaiting && issue!="")
            {
                if(balance.Stone==-1 && balance.Planks>=Town.ExportBatch && town.PickupIssue(Good.Plank)=="")
                    hint+="\nTrade 2 spare planks for the last stone";
                if(balance.Planks==-1 && balance.Stone>=Town.ExportBatch && town.PickupIssue(Good.Stone)=="")
                    hint+="\nTrade 2 spare stone for the last plank";
            }
            Label(x,y+312,width,47,hint,15,true,Gold);
            string title=stage==0 ? "Lay footings" : stage==1 ? "Raise frame" : "Open the hall";
            if(needsCraft) RiverButton(x+5,y+369,width/2-9);
            else if(limited is int workshop)
            {
                if(Button(x+5,y+369,width/2-9,"View orders",true,size:16))
                {
                    SelectSite(workshop,true);
                    editingOrders=true;
                    return;
                }
            }
            else if(Button(x+5,y+369,width/2-9,title,true,issue=="",17) && town.RaiseHall() && !Save())
                Notice("Stage built · Could not save");
            if(Button(x+width/2+4,y+369,width/2-9,"Review offers",size:16))
            { ShowPost(); merchantPage=true; }
        }
    }
}
