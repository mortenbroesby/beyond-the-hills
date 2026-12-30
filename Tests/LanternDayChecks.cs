using Hills;
using System;

static class LanternDayChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }
    static Town Restore(Town t)
    {
        var copy=BreadRouteChecks.Copy(t);
        Check(copy.ValidOpening() && copy.ValidLanternDay(),"Restore personal progress");
        return copy;
    }
    internal static void Run()
    {
        var t=Town.NewJourney(10);
        int coins=t.Coins;
        Check(!t.StartKitchen() && !t.BuyStew(false) && !t.AcceptBeacon(),"No remote orders");
        t.MoveTo(t.InnX,t.InnZ+1);
        for(int i=0;i<500 && t.HasTarget;i++) t.Tick(.05f);
        Check(t.AtInn && !t.BuyStew(false) && !t.BuyStew(true) && t.StartKitchen(),"An empty purse");
        t.Tick(2);
        t=Restore(t);
        t.MoveTo(0,1);
        t.Tick(1);
        Check(t.KitchenTicks==0 && t.Purse==0,"Walking out cancels the shift");
        t.MoveTo(t.InnX,t.InnZ+1);
        t.Tick(5);
        Check(t.StartKitchen(),"Restart shift");
        t.Tick(2);
        t=Restore(t);
        t.Tick(5);
        Check(t.Purse==3 && !t.StartKitchen() && t.BuyStew(false) && t.Purse==1,"Paid once");
        t.GrilledFish=2;
        Check(t.BuyStew(true) && !t.BuyStew(true) && t.GrilledFish==1 && t.Coins==coins,"Finite stew, personal barter");
        Check(t.AcceptEvening() && t.WaitForInn() && t.JoinEvening(),"Meet the visitor");
        Check(t.AskEdda() && !t.AskEdda() && !t.ChooseWelcome(true),"Learn Edda’s preference");
        Check(t.OfferEddaFish() && t.GrilledFish==0 && !t.OfferEddaFish(),"One gift");
        var other=Restore(t);
        Check(other.ChooseWelcome(false) && other.StewPrice==1 && !other.ChooseWelcome(true),"A cheaper bowl");
        Check(t.ChooseWelcome(true) && !t.ChooseWelcome(false) && t.KitchenPay==4,"Better pay");
        Check(t.AcceptBeacon() && !t.AcceptBeacon() && !t.LightBeacon(),"Listen and volunteer");
        t.MoveTo(t.PostX,Town.PostZ+1);
        t.Tick(16);
        Check(t.LightBeacon() && !t.LightBeacon() && !t.ClaimBeacon(),"Hang one lamp at Signe’s");
        t=Restore(t);
        t.MoveTo(t.InnX,t.InnZ+1);
        for(int i=0;i<500 && t.HasTarget;i++) t.Tick(.05f);
        Check(t.ClaimBeacon() && !Restore(t).ClaimBeacon() && t.Purse==6 && t.Coins==coins,"Personal reward");
        t.SleepAtInn();
        Check(t.StartKitchen() && t.StewLeft==2,"A fresh day");
        t.Tick(8);
        Check(t.Purse==10 && Restore(t).KitchenPay==4,"Edda keeps her word");
        t.BonusShifts=t.Shifts+1;
        Check(!t.ValidLanternDay(),"Reject invented wages");
    }
}
