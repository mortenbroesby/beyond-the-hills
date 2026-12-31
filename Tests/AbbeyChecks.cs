using System;
using Hills;

static class AbbeyChecks
{
    static void Check(bool success,string detail)
    {
        if(!success) throw new Exception("Birch Abbey "+detail);
    }

    static void Walk(Town t,int x,int z)
    {
        Check(t.MoveTo(x,z)=="","route");
        for(int i=0;i<2400 && t.HasTarget;i++) t.Tick(.05f);
        Check(!t.HasTarget,"arrival");
    }

    public static void Run()
    {
        foreach(bool village in new[]{false,true})
        {
            var t=Town.RiverMeadow(9,Difficulty.Normal,village);
            if(village) Check(t.TakeControl(t.Player),"guide");
            var clue=t.SecretAt(Secret.Abbey);
            Check(!t.VisitAbbey(AbbeyOffer.Bread) && !t.Known(clue.X,clue.Z),"remote");
            var bad=BreadRouteChecks.Copy(t);
            bad.AbbeyGift=AbbeyOffer.Manuscript;
            bad.AbbeyDay=t.Day;
            Check(!SettlementCheckpoint.Accepts(bad,false),"undiscovered");
            Walk(t,clue.X,clue.Z+1);
            Check(t.AtSecret(Secret.Abbey) && !t.Discover(Secret.Abbey) && !t.VisitAbbey((AbbeyOffer)99),"inspect");
            bad=BreadRouteChecks.Copy(t);
            Array.Fill(bad.Workers[bad.Player].Slots,new PackSlot {Good=Good.Log,Count=1});
            Check(!bad.VisitAbbey(AbbeyOffer.Bread) && bad.AbbeyDay==0,"full");
            var food=BreadRouteChecks.Copy(t);
            var w=food.Workers[food.Player];
            int bread=w.Count(Good.Bread);
            Check(food.VisitAbbey(AbbeyOffer.Bread) && w.Count(Good.Bread)==bread+2 &&
                !food.VisitAbbey(AbbeyOffer.Manuscript) && SettlementCheckpoint.Accepts(food,false),"bread");
            food.ManuscriptRead=true;
            Check(!SettlementCheckpoint.Accepts(food,false),"unearned credit");
            Check(t.VisitAbbey(AbbeyOffer.Manuscript) && t.AbbeyDay==t.Day,"copy");
            t=BreadRouteChecks.Copy(t);
            Check(SettlementCheckpoint.Accepts(t,false) && !t.VisitAbbey(AbbeyOffer.Bread) &&
                !t.VisitAbbey(AbbeyOffer.Manuscript),"once");
            bad=BreadRouteChecks.Copy(t);
            bad.AbbeyDay=t.Day+1;
            Check(!SettlementCheckpoint.Accepts(bad,false),"future");
            bad.AbbeyDay=0;
            Check(!SettlementCheckpoint.Accepts(bad,false),"missing day");
            bad.AbbeyDay=t.Day;
            bad.AbbeyGift=(AbbeyOffer)99;
            Check(!SettlementCheckpoint.Accepts(bad,false),"unknown");
            if(!village)
            {
                t.ManuscriptRead=true;
                Check(!SettlementCheckpoint.Accepts(t,false),"premature");
                t.ManuscriptRead=false;
                Walk(t,0,1);
                Check(t.OrderVillage(-5,0,0),"found");
                t.Tick(5);
                for(int i=0;i<2400 && !t.HallReady;i++) t.Tick(.05f);
            }
            Check(t.HallReady && !t.ManuscriptRead && t.KnowledgeTicks==0,"wait for school");
            t.ManuscriptRead=true;
            Check(!SettlementCheckpoint.Accepts(t,false),"unearned reading");
            t.ManuscriptRead=false;
            foreach(var kind in new[]{Kind.Woodcutter,Kind.Sawmill,Kind.School})
            {
                bool ordered=false;
                for(int r=1;r<=16 && !ordered;r++)
                for(int z=-r;z<=r && !ordered;z++)
                for(int x=-r;x<=r && !ordered;x++)
                    if(Math.Max(Math.Abs(x),Math.Abs(z))==r) ordered=t.Place(kind,x,z);
                Check(ordered,"order "+kind);
            }
            for(int i=0;i<9600 && (!t.Sites[t.SchoolIndex].Complete || t.AvailableScholar<0);i++) t.Tick(.05f);
            Check(SettlementCheckpoint.Accepts(t,false),"school checkpoint");
            Check(t.AssignScholar() && !t.ManuscriptRead,"walking scholar "+village+" "+t.Sites[t.SchoolIndex].Status);
            for(int i=0;i<2400 && !t.ManuscriptRead;i++) t.Tick(.05f);
            Check(t.ManuscriptRead && t.KnowledgeTicks==201 && !t.BuyKnowledge(Study.Joinery),"first lesson");
            t=BreadRouteChecks.Copy(t);
            t.Tick(.05f);
            Check(t.ManuscriptRead && t.KnowledgeTicks==202 && SettlementCheckpoint.Accepts(t,false),"reload");
            for(int i=0;i<200 && t.KnowledgePoints<30;i++) t.Tick(.05f);
            Check(t.BuyKnowledge(Study.Nursery) && t.KnowledgeTicks==0 &&
                SettlementCheckpoint.Accepts(BreadRouteChecks.Copy(t),false),"spent credit");
        }
        Console.WriteLine("Passed Birch Abbey, pack custody, founding and a single manuscript reading.");
    }
}
