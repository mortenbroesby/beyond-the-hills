namespace Hills
{
    public sealed partial class ValleyGame
    {
        enum TimberChoice { Home, Mill, Bridge, Fires, Bid }
        TimberChoice timberChoice;

        void TimberReport(float x,float y,float width)
        {
            var plan=town.TimberPlan();
            Label(x,y,width,32,$"Village · {Logs(plan.Logs)} · {plan.Stock.Planks} planks · {plan.Stock.Stone} stone",16,true,Gold);
            void Option(TimberChoice choice,string label)
            {
                if(Button(x,y+35+46*(int)choice,width,label,timberChoice==choice,true,16,42))
                    timberChoice=choice;
            }
            Option(TimberChoice.Home,"Turf cottage · "+new BuildingCost(Kind.Cottage));
            Option(TimberChoice.Mill,"Sawmill · "+new BuildingCost(Kind.Sawmill));
            Option(TimberChoice.Bridge,"Bridge · 1 plank");
            Option(TimberChoice.Fires,"Winter fires · "+Logs(plan.Demand)+" per night");
            Option(TimberChoice.Bid,plan.Sales==0 ? "Merchant · Sales closed" :
                $"Merchant · 1 log for {plan.Price} {(plan.Price==1 ? "coin" : "coins")}");

            string Balance(int n) => n<0 ? $"{-n} short" : $"{n} left";
            string sales=plan.Sales==1 ? "1 sale left" : $"{plan.Sales} sales left";
            string warm=plan.Nights==0 ? "No fires left this winter" : plan.Demand==0 ? "No occupied homes" :
                $"If heated · {plan.Warm} of {plan.Nights} nights warm";
            string title,detail,action;
            switch(timberChoice)
            {
                case TimberChoice.Home:
                    title=$"+{Site.CapacityOf(Kind.Cottage)} beds · Planks {Balance(plan.CottageLeft.Planks)}";
                    detail="After active orders and timber reserves. Choose a site to check shelter.";
                    action="Plan cottage";
                    break;
                case TimberChoice.Mill:
                    title=$"Planks {Balance(plan.MillLeft.Planks)} · Stone {Balance(plan.MillLeft.Stone)}";
                    detail=$"After orders and reserves. Next staffed load yields {plan.BoardsPerLog} planks. {Logs(plan.WorkLogs)} free for workshops.";
                    action="Plan sawmill";
                    break;
                case TimberChoice.Bridge:
                    title="After orders and reserves · Planks "+Balance(plan.BridgeLeft.Planks);
                    detail=plan.SpareBridgePlank ? "Takes one plank on confirmation. Leave two tiles clear beside buildings." :
                        "No spare plank to send. You can still inspect the riverbanks.";
                    action="Plan bridge";
                    break;
                case TimberChoice.Fires:
                    title=warm;
                    detail=$"Workshop supply · Heating now {(town.HeatingTrial ? "on" : "off")}\nFires on · {Logs(plan.WorkWithHeat)}    Fires off · {Logs(plan.WorkWithoutHeat)}";
                    action="Winter fires";
                    break;
                default:
                    title=plan.Sales==0 ? "Sales reopen tomorrow" : plan.Logs==0 ? $"No shared logs · {sales}" :
                        town.Coins>int.MaxValue-plan.Price ? $"Purse full · {sales}" :
                        $"{sales} · Sell one and keep {Logs(plan.Logs-1)}";
                    detail=plan.Sales==0 || plan.Logs==0 || plan.Demand==0 || plan.Nights==0 ? warm :
                        $"If heated · {plan.Warm} → {plan.AfterSale} warm nights from stores. "+(town.AtPost ? "Sales pay the village." : "Check the price again on arrival.");
                    action="Post prices";
                    break;
            }
            Label(x,y+267,width,34,title,16,true,Gold);
            Label(x,y+302,width,60,detail,15);
            float back=width*.36f;
            if(Button(x,y+366,back,"Readiness",size:15)) { Back(); return; }
            bool build=timberChoice is TimberChoice.Home or TimberChoice.Mill or TimberChoice.Bridge;
            if(!Button(x+back+6,y+366,width-back-6,Personal && build ? "Village · "+action : action,true,size:15)) return;
            switch(timberChoice)
            {
                case TimberChoice.Home: RequestVillage(()=>PlaceMode(Kind.Cottage)); break;
                case TimberChoice.Mill: RequestVillage(()=>PlaceMode(Kind.Sawmill)); break;
                case TimberChoice.Bridge: RequestVillage(()=>BridgeMode()); break;
                case TimberChoice.Fires: page=HeatPage; break;
                case TimberChoice.Bid: ShowPost(); break;
            }
        }
    }
}
