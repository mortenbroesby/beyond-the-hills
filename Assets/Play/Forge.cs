using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        enum Metal { None, Copper, Iron, Brass, Gold, CopperPick, IronTool, Grip, Inlay, Recycle }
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
                    var r=new Rect(x+(index%2)*(half+6),y+27+(index/2)*49+(index/4)*27,half,45);
                    bool chosen=!narrow && selected;
                    ActionPlate(r,r.Contains(pointer),chosen);
                    float inset=0;
                    bool ingot=action is Metal.Copper or Metal.Iron or Metal.Brass or Metal.Gold;
                    if(tool!=Gear.None || ingot)
                    {
                        inset=37;
                        if(tool!=Gear.None)
                            ItemPicture(new PackSlot { Tool=tool,Count=1 },r.x+5,r.y+6,33);
                        else PackPicture(action switch {
                            Metal.Copper=>PackArt.Copper, Metal.Brass=>PackArt.Brass,
                            Metal.Gold=>PackArt.Gold, _=>PackArt.Iron },r.x+5,r.y+6,33);
                    }
                    string caption=ingot ? action.ToString() : name;
                    Label(r.x+inset,r.y,r.width-inset-3,r.height,caption,16,true,chosen ? Ink : Cream);
                    if(ActionAt(r,name))
                    {
                        if(action==Metal.None) ChooseRecipe(tool);
                        else ChooseMetal(action);
                    }
                }
                void Group(float top,string title,float gap)
                {
                    float line=(left-gap)/2;
                    Rule(x+2,top+13,line-2);
                    Rule(x+left-line,top+13,line-2);
                    Label(x,top,left,26,title,17,true,Gold,titleFont);
                }
                Group(y,"Tools",66);
                Entry(0,"Pickaxe",Metal.None,Gear.Pickaxe);
                Entry(1,"Axe",Metal.None,Gear.Axe);
                Entry(2,"Hammer",Metal.None,Gear.Hammer);
                Entry(3,"Recycle tool",Metal.Recycle);
                Group(y+125,"Ingots",74);
                Entry(4,"Copper ingot",Metal.Copper);
                Entry(5,"Iron ingot",Metal.Iron);
                Entry(6,"Brass ingot",Metal.Brass);
                Entry(7,"Gold ingot",Metal.Gold);
                Group(y+250,"Upgrade equipped tool",200);
                Entry(8,"Copper pick",Metal.CopperPick);
                Entry(9,"Iron tool",Metal.IronTool);
                Entry(10,"Brass grip",Metal.Grip);
                Entry(11,"Gold inlay",Metal.Inlay);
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
            string use=tool==Gear.Axe ? "Fell firs faster" : tool==Gear.Pickaxe ? "Mine at a quarry or gem mine" : "Speed up building work";
            ItemPicture(new PackSlot { Tool=tool,Count=1 },x+3,y+3,54);
            Label(x+57,y,width-57,32,tool.ToString(),21,true,Gold);
            Label(x+57,y+30,width-57,30,use,16);
            Box(new Rect(x,y+68,width,29),Binding,8);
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
                recipe.Reserved ? town.HallReady ? "Materials reserved for timber production" : "Camp planks reserved until the hall is built" :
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
            Ingot kind=metal switch {
                Metal.Copper or Metal.CopperPick=>Ingot.Copper,
                Metal.Brass or Metal.Grip=>Ingot.Brass,
                Metal.Gold or Metal.Inlay=>Ingot.Gold,
                _=>Ingot.Iron
            };
            bool copper=kind==Ingot.Copper;
            int bars=town.Bars(kind);
            string name=kind.ToString();
            if(metal is Metal.Grip or Metal.Inlay)
            {
                bool grip=metal==Metal.Grip;
                Fitting fit=grip ? Fitting.Brass : Fitting.Gold;
                Label(x,y,width,38,grip ? "Brass grip" : "Gold inlay",21,true,Gold);
                Label(x,y+43,width,63,grip ? "Axes, hammers and pickaxes\nSpend about 20% less time working." :
                    "Pickaxes only · Extra ore on full hauls\nExtra stone per quarry batch",16);
                Label(x,y+110,width,42,ToolName(w),18,true);
                Label(x,y+155,width,44,$"Cost · 1 {name.ToLowerInvariant()} ingot · {bars} stored",16,true,Gold);
                string hint=w.Fitted!=Fitting.None ? "One fitting per tool. Recycle to reclaim." :
                    w.Gear==Gear.None || w.Gear==Gear.Lantern || (!grip && w.Gear!=Gear.Pickaxe) ?
                    (grip ? "Equip a working tool first" : "Equip a pickaxe first") :
                    bars==0 ? $"Choose {name} ingot to smelt one" : "Stays on the tool when exchanged";
                Label(x,y+203,width,55,hint,15);
                if(!town.AtHall) WalkToStores(x,y+268,width);
                else if(Button(x,y+268,width,grip ? "Fit brass grip" : "Fit gold inlay",true,town.CanFit(fit))) town.FitTool(fit);
                return;
            }
            if(metal is Metal.Copper or Metal.Iron or Metal.Brass or Metal.Gold)
            {
                Good raw=Town.OreFor(kind);
                bool alloy=kind==Ingot.Brass;
                int held=raw==Good.None ? w.Ore : w.Count(raw);
                int ore=raw==Good.None ? town.Ore : town.Available(raw);
                int limit=town.SmeltLimit(kind);
                PackPicture(PackArt.Iron+(int)kind,x+3,y,36);
                Label(x+39,y,width-39,35,name+" ingot  ·  "+bars+" stored",19,true,Gold,titleFont);
                string source=kind switch {
                    Ingot.Brass=>"Smelt copper first. Find zinc at quarry\nlevel 2 or Trading post → Ores.",
                    Ingot.Gold=>"Quarry level 3, deep in the gem mine\nor Trading post → Ores.",
                    Ingot.Copper=>"Quarry, gem mine entrance\nor Trading post → Ores.",
                    _=>"Mine iron ore at the quarry."
                };
                Label(x,y+35,width,40,source,15);
                string stock=alloy ? $"{town.CopperIngots} copper · {ore} zinc" : $"{ore} ore";
                int logs=town.Available(Good.Log);
                Label(x,y+79,width,32,$"Hall · {stock} · {logs} log{(logs==1 ? "" : "s")}",16,true);
                string input=raw==Good.None ? "iron" : raw.ToString().ToLowerInvariant();
                if(Button(x,y+114,width,$"Unload {held} {input} ore",false,town.AtHall && held>0,16))
                    town.UnloadOre(kind);
                string costs=alloy ? $"{batch} copper + {batch} zinc" : $"{batch*2} ore";
                Label(x,y+166,width,37,$"{costs} + {batch} log{(batch==1 ? "" : "s")} → {batch} ingot{(batch==1 ? "" : "s")}",alloy ? 15 : 18,true,Gold);
                float third=(width-12)/3;
                if(Button(x,y+211,third,"−",false,batch>1)) batch--;
                if(Button(x+third+6,y+211,third,"+",false,batch<limit)) batch++;
                if(Button(x+2*third+12,y+211,third,"Max",false,limit>0)) batch=limit;
                if(!town.AtHall) WalkToStores(x,y+268,width);
                else if(Button(x,y+268,width,"Smelt "+batch,true,batch<=limit) && town.Refine(kind,batch)) batch=1;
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
            Label(x,y,width,35,$"Pack {w.Packed}/{Town.PackSize} · {logs} log{(logs==1 ? "" : "s")} · {town.MiningDuration/(20f*SimulationClock.ClockRate):0.##} s per swing",16,true,Gold);
            for(int i=1;i<=town.Veins.Length;i++)
            {
                float top=y+40+(i-1)*65;
                float left=x+6+13*(i-1);
                bool here=town.Depth==i;
                Outline(new Rect(left,top,width-(left-x)-6,60),here ? Moss : FjordInk,here ? Gold : Line,12,1);
                for(int rung=0;rung<3;rung++) Box(new Rect(left-5,top+9+rung*15,12,3),Brass,1);
                if(here) Portrait(town.Controlled,left+10,top+2,55);
                else SupplyIcon(left+16,top+8,43,i==1 ? Good.Copper : i==2 ? Good.Zinc : Good.Gold);
                Label(left+62,top+3,width-(left-x)-80,28,i==1?"Upper drift":i==2?"Middle vein":"Deep seam",18,true,here?Gold:Cream);
                Label(left+62,top+29,width-(left-x)-80,25,$"{town.Veins[i-1]} left · {i} ore before bonus",15);
            }
            bool busy=town.MiningTicks>0;
            string current=town.MiningOre==Good.None ? "iron" : town.MiningOre.ToString().ToLowerInvariant();
            string detail=busy ? $"Mining {current}…" : town.Veins[town.Depth-1]==0 ? "Seam exhausted" :
                w.Fitted==Fitting.Gold ? "Inlay · +1 on full hauls with room" :
                town.Depth==3 ? "All ores share the same seam" : "Zinc at level 2 · Gold at level 3";
            Label(x,y+232,width,28,detail,15,true,Gold);
            if(busy) Box(new Rect(x+6,y+258,(width-12)*(1f-(float)town.MiningTicks/town.MiningDuration),4),Gold,2);
            float half=width/2-3;
            void Extract(Good ore,string label,float dx,float dy,int level)
            {
                int count=town.MineYield(ore);
                string caption=town.Depth<level ? $"{label} · Lv {level}" : count==0 ? label+(town.Veins[town.Depth-1]>0 ? " · Full" : "") :
                    count<town.Depth ? $"Chip 1 {label}" : $"{label} ×{count}";
                if(Button(dx,dy,half,caption,false,!busy && count>0,16)) town.StartMining(ore);
            }
            Extract(Good.None,"Iron",x,y+264,1);
            Extract(Good.Copper,"Copper",x+half+6,y+264,1);
            Extract(Good.Zinc,"Zinc",x,y+312,2);
            Extract(Good.Gold,"Gold",x+half+6,y+312,3);
            if(Button(x,y+361,half,"Descend · 1 log",false,!busy && logs>0 && town.Depth<3,16)) town.Descend();
            if(Button(x+half+6,y+361,half,"Surface")) Back();
        }
    }
}
