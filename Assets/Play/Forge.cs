using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        enum Metal { None, Copper, Iron, CopperPick, IronTool, Recycle }
        Metal metal;
        int batch;
        bool recipeDetail;
        Town.RecipeQuote recipe;
        string craftResult;
        float craftedUntil;

        void ResetCraft()
        {
            ChooseRecipe(Gear.Pickaxe);
            recipeDetail=false;
        }

        void ChooseRecipe(Gear tool)
        {
            metal=Metal.None;
            recipe=town.Quote(tool);
            recipeDetail=true;
            craftResult="";
        }

        void ChooseMetal(Metal action)
        {
            metal=action;
            recipeDetail=true;
            batch=1;
        }

        void Forge(float x,float y,float width)
        {
            float left=narrow ? width : 272;
            if(!narrow || !recipeDetail)
            {
                float half=(left-6)/2;
                void Entry(int index,string name,Metal action,Gear tool=Gear.None)
                {
                    bool selected=metal==action && (action!=Metal.None || recipe.Tool==tool);
                    if(Button(x+(index%2)*(half+6),y+32+(index/2)*83,half,name,!narrow && selected,true,16,48))
                    {
                        if(action==Metal.None) ChooseRecipe(tool);
                        else ChooseMetal(action);
                    }
                }
                Label(x,y,left,30,"Make a tool",17,true,Gold);
                Entry(0,"Pickaxe",Metal.None,Gear.Pickaxe);
                Entry(1,"Axe",Metal.None,Gear.Axe);
                Entry(2,"Hammer",Metal.None,Gear.Hammer);
                Entry(3,"Recycle tool",Metal.Recycle);
                Label(x,y+83,left,30,"Build or recycle",17,true,Gold);
                Label(x,y+166,left,30,"Smelt ingots",17,true,Gold);
                Entry(4,"Copper ingot",Metal.Copper);
                Entry(5,"Iron ingot",Metal.Iron);
                Label(x,y+249,left,30,"Upgrade in hand",17,true,Gold);
                Entry(6,"Copper pick",Metal.CopperPick);
                Entry(7,"Iron tool",Metal.IronTool);
                Label(x,y+332,left,36,town.AtHall ? "At the hall forge" : "Browse anywhere · Craft at hall",15);
            }
            if(!narrow || recipeDetail)
            {
                float dx=narrow ? x : x+left+14, dw=narrow ? width : width-left-14;
                if(metal==Metal.None) RecipeDetails(dx,y,dw);
                else MetalDetails(dx,y,dw);
                if(narrow && Button(dx,y+327,dw,"All recipes",size:16)) recipeDetail=false;
            }
            if(Button(x,y+377,width,"Back to pack")) Open(Panel.Pack);
        }

        void RecipeDetails(float x,float y,float width)
        {
            var tool=recipe.Tool;
            string use=tool==Gear.Axe ? "Fell firs faster" : tool==Gear.Pickaxe ? "Mine at a quarry or cave" : "Speed up building work";
            Label(x,y,width,34,tool+"   ·   Hall forge",21,true,Gold);
            Label(x,y+32,width,28,use,16);
            Rule(x+5,y+65,width-10);
            Label(x,y+68,width*.37f,29,"Cost",15,true,Gold);
            Label(x+width*.38f,y+68,width*.2f,29,"Pack",15,true,Gold);
            Label(x+width*.58f,y+68,width*.2f,29,"Hall",15,true,Gold);
            Label(x+width*.78f,y+68,width*.2f,29,"Short",15,true,Gold);
            void Cost(float dy,string name,int pack,int hall,int missing)
            {
                Label(x,y+dy,width*.37f,34,name,16,true);
                Label(x+width*.38f,y+dy,width*.2f,34,pack.ToString(),17);
                Label(x+width*.58f,y+dy,width*.2f,34,hall.ToString(),17);
                Label(x+width*.78f,y+dy,width*.2f,34,missing.ToString(),17,missing>0,missing>0 ? Gold : Cream);
            }
            Cost(98,tool==Gear.Hammer ? "2 planks" : "1 plank",recipe.PackPlanks,recipe.HallPlanks,recipe.MissingPlanks);
            if(tool!=Gear.Hammer) Cost(132,"1 stone",recipe.PackStone,recipe.HallStone,recipe.MissingStone);
            Rule(x+5,y+168,width-10);
            bool changed=!recipe.Equals(town.Quote(tool));
            string reason=changed ? "Supplies changed. Review the cost." :
                recipe.Reserved ? town.HallReady ? "Planks reserved for timber production" : "Camp planks reserved until the hall is built" :
                recipe.MissingPlanks+recipe.MissingStone>0 ? "Collect the missing materials." :
                !recipe.HasRoom ? "Free a slot in your pack." :
                !recipe.AtStation ? "Return to the hall to craft." : "Uses pack first. Equips the new tool.";
            Label(x,y+171,width,49,!changed && Time.unscaledTime<craftedUntil && craftResult!="" ? craftResult : reason,16,true,Gold);
            if(changed)
            {
                if(Button(x,y+225,width,"Refresh cost",true)) ChooseRecipe(tool);
            }
            else if(!recipe.AtStation) WalkToStores(x,y+225,width);
            else if(Button(x,y+225,width,"Craft "+tool.ToString().ToLowerInvariant(),true,recipe.Ready))
            {
                if(town.Craft(recipe))
                {
                    recipe=town.Quote(tool);
                    craftedUntil=Time.unscaledTime+2.5f;
                    craftResult=tool+" equipped   ·   Slot "+(town.Workers[town.Controlled].Equipped+1);
                }
            }
            Label(x,y+276,width,46,tool==Gear.Hammer ? "Planks · Sawmill or trading post" :
                "Planks · Sawmill     Stone · Quarry\nBuy either at the trading post",15);
        }

        void MetalDetails(float x,float y,float width)
        {
            Worker w=town.Workers[town.Controlled];
            bool copper=metal==Metal.Copper || metal==Metal.CopperPick;
            int bars=copper ? town.CopperIngots : town.Iron;
            string name=copper ? "Copper" : "Iron";
            if(metal==Metal.Copper || metal==Metal.Iron)
            {
                int held=copper ? w.Count(Good.Copper) : w.Ore;
                int ore=copper ? town.Available(Good.Copper) : town.Ore;
                int limit=town.SmeltLimit(copper);
                Label(x,y,width,35,name+" ingot  ·  "+bars+" stored",20,true,Gold);
                Label(x,y+35,width,40,copper ? "Mine at the quarry or troll cave,\nor buy ore at the trading post." :
                    "Mine at the quarry or collect ore\nfrom a fallen troll.",15);
                Label(x,y+79,width,32,$"Hall   ·   {ore} ore   ·   {town.Available(Good.Log)} logs",17,true);
                if(Button(x,y+114,width,$"Unload {held} "+name.ToLowerInvariant()+" ore",false,town.AtHall && held>0,16))
                    town.UnloadOre(copper);
                Label(x,y+166,width,37,$"{batch*2} ore + {batch} log{(batch==1 ? "" : "s")}  →  {batch} ingot{(batch==1 ? "" : "s")}",18,true,Gold);
                float third=(width-12)/3;
                if(Button(x,y+211,third,"−",false,batch>1)) batch--;
                if(Button(x+third+6,y+211,third,"+",false,batch<limit)) batch++;
                if(Button(x+2*third+12,y+211,third,"Max",false,limit>0)) batch=limit;
                if(!town.AtHall) WalkToStores(x,y+268,width);
                else if(Button(x,y+268,width,"Smelt "+batch,true,batch<=limit) && town.Refine(copper,batch)) batch=1;
                return;
            }

            bool recycle=metal==Metal.Recycle;
            bool tool=w.Gear!=Gear.None && w.Gear!=Gear.Lantern;
            bool allowed=recycle ? tool : copper ? town.CanUpgradeCopper : tool && !w.IronTool && bars>0;
            Label(x,y,width,38,recycle ? "Recycle at hall" : name+" upgrade",21,true,Gold);
            if(tool) ItemPicture(w.Slots[w.Equipped],x+width/2-26,y+43,52);
            Label(x,y+99,width,38,ToolName(w),19,true);
            string benefit=recycle ? "Recover materials and metal" :
                copper ? "25% less time per mining swing\nand quarry stone batch" :
                w.Gear==Gear.Pickaxe ? "Half the basic mining time" : "Faster work with this tool";
            Label(x,y+140,width,50,benefit,16,true,Gold);
            string need=!tool || (copper && w.Gear!=Gear.Pickaxe) ? copper ? "Equip a pickaxe in your pack" : "Equip a tool in your pack" :
                recycle ? "Removes the equipped tool" : w.IronTool || (copper && w.CopperTool) ? "Already upgraded" :
                bars==0 ? "Smelt "+name.ToLowerInvariant()+" at the hall first" :
                $"Costs 1 ingot · {bars} stored"+(w.CopperTool ? "\nReturns one copper ingot" : "");
            Label(x,y+197,width,57,need,16);
            if(!town.AtHall) WalkToStores(x,y+268,width);
            else if(Button(x,y+268,width,recycle ? "Recycle equipped" : "Upgrade to "+name.ToLowerInvariant(),true,allowed))
            {
                if(recycle) town.Recycle();
                else if(copper) town.UpgradeCopper();
                else town.Upgrade();
            }
        }

        void Mine(float x,float y,float width)
        {
            Worker w=town.Workers[town.Controlled];
            int logs=w.Count(Good.Log);
            Label(x,y,width,35,$"Pack {w.Packed} / {Town.PackSize}   ·   {w.Ore} Fe   ·   {w.Count(Good.Copper)} Cu   ·   {logs} logs",17,true,Gold);
            for(int i=1;i<=town.Veins.Length;i++)
            {
                float top=y+40+(i-1)*65;
                float left=x+6+13*(i-1);
                bool here=town.Depth==i;
                Inset(new Rect(left,top,width-(left-x)-6,60),here?Moss:Walnut);
                for(int rung=0;rung<3;rung++) Box(new Rect(left-5,top+9+rung*15,12,3),Brass,1);
                if(here) Portrait(town.Controlled,left+10,top+2,55);
                else Icon(left+16,top+8,43,2);
                Label(left+62,top+3,width-(left-x)-80,28,i==1?"Upper drift":i==2?"Middle vein":"Deep seam",18,true,here?Gold:Cream);
                Label(left+62,top+29,width-(left-x)-80,25,$"{town.Veins[i-1]} left   ·   {i} ore per haul",15);
            }
            bool busy=town.MiningTicks>0;
            int leftInSeam=town.Veins[town.Depth-1];
            bool chip=town.Depth>1 && town.MiningYield==1;
            string detail=busy?(town.MiningCopper ? "Mining copper…" : chip ? "Chipping one piece…" : "Mining iron…") :
                leftInSeam==0?"Seam exhausted" :
                w.OreRoom==0 && town.CopperYield==0?"Pack full" :
                chip?(leftInSeam<town.Depth?"Only fragments remain":"Too little space for a full haul") :
                town.Depth==3?"Lowest level reached":"Each descent uses one packed log";
            Label(x,y+235,width,36,detail,15,true,Gold);
            if(busy) Box(new Rect(x+6,y+269,(width-12)*(1f-(float)town.MiningTicks/town.MiningDuration),4),Gold,2);
            float half=width/2-3;
            if(Button(x,y+282,half,chip ? "Chip 1 iron" : $"Iron ×{town.Depth}",true,town.CanMine || town.CanChip,16))
            {
                if(chip) town.ChipOre();
                else town.MineOre();
            }
            if(Button(x+half+6,y+282,half,$"Copper ×{town.CopperYield}",true,!busy && town.CopperYield>0,16)) town.MineCopper();
            if(Button(x,y+336,half,"Descend · 1 log",false,!busy && logs>0 && town.Depth<3,16)) town.Descend();
            if(Button(x+half+6,y+336,half,"Surface")) { Back(); return; }
            Label(x,y+384,width,36,busy?"Leaving stops this swing.":$"{town.MiningDuration/(20f*SimulationClock.ClockRate):0.##} s per swing · Smelt at the hall",15);
        }
    }
}
