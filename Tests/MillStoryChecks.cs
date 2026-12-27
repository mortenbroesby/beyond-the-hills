using Hills;
using System;

static class MillStoryChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    static void Walk(Town t,int x,int z)
    {
        string issue=t.MoveTo(x,z);
        Check(issue=="",$"Walk to {x},{z} {issue}");
        t.Tick(28,busy:true); // Keep the mill interaction active on arrival.
    }

    static Town Restore(Town t)
    {
        t=BreadRouteChecks.Copy(t);
        Check(t.ValidOpening(),"Keep the mill story on restore");
        return t;
    }

    internal static void Run()
    {
        var t=Town.NewJourney(18);
        Walk(t,t.PostX,Town.PostZ+1);
        Check(!t.TakeMillLetter() && t.AcceptFavour(),"A personal introduction first");
        t.GrilledFish=1;
        Check(t.ShareSupper() && t.Mill==MillStage.Quiet,"Supper alone never accepts a job");
        Check(t.TakeMillLetter() && !t.TakeMillLetter() && !t.DeliverMillLetter(),"Carry one letter");
        t=Restore(t);
        Walk(t,t.MillX,t.MillZ+1);
        Check(t.DeliverMillLetter() && !t.RecoverHub() && !t.RepairMill(),"Nils needs the missing part");
        Walk(t,t.PartX-1,t.PartZ);
        Check(t.RecoverHub() && !t.RecoverHub() && !t.RepairMill(),"Find one hub");
        Walk(t,t.MillX,t.MillZ+1);
        Check(t.RepairMill() && !t.RepairMill() && t.Timber==0 && !t.AgreeToMill(),"Use one log");
        t=Restore(t);
        Check(t.MillRepaired && t.TakeMillGift() && !t.TakeMillGift(),"A single gift");
        Walk(t,t.PostX,Town.PostZ+1);
        Check(t.TellSigne() && !t.TellSigne(),"Bring news back once");
        Check(t.ChopNearestFir()=="","Cut another log");
        t.Tick(20);
        Walk(t,-4,1);
        Check(t.PitchCamp(-4,0),"Make a home");
        t.Tick(6);
        Check(t.SettleHere(false),"Start the hall");
        t.Tick(18,busy:true); // Stay at the hall for the pack transfer.
        t=Restore(t);
        Check(t.MillNews && t.Transfer(Good.Flour,false) && t.Transfer(Good.Grain,true),"Stock and pack");
        Walk(t,t.MillX,t.MillZ+1);
        Check(!t.StartGrinding() && t.AgreeToMill() && t.StartGrinding() && !t.StartGrinding() &&
            t.Workers[t.Player].Count(Good.Grain)==0 && !t.CollectFlour(),"A timed order with one input");
        t.Tick(1);
        t=Restore(t);
        Walk(t,t.HomeX,t.HomeZ);
        Check(!t.CollectFlour(),"Collect in person");
        Walk(t,t.MillX,t.MillZ+1);
        t=Restore(t);
        var full=Restore(t);
        Check(full.Workers[full.Player].Add(Good.Stone,full.Workers[full.Player].Room(Good.Stone)) && !full.CollectFlour() &&
            full.FlourReady,"A full pack leaves the sack with Nils");
        Check(t.CollectFlour() && !t.CollectFlour(),"A single sack");
        Walk(t,t.HomeX,t.HomeZ);
        Check(t.Transfer(Good.Flour,false) && t.Available(Good.Flour)==2,"Bring flour into the economy");
        t.Mill=MillStage.Letter;
        Check(!t.ValidOpening(),"Reject news before repair");
        t=Town.NewJourney();
        t.GrindingTicks=12;
        Check(!t.ValidOpening(),"Reject an unearned batch");
        Console.WriteLine("Passed Nils, repair, founding, gift, agreement, flour delivery and recovery.");
    }
}
