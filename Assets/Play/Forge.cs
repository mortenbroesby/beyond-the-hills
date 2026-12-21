using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool metalwork, recipeDetail;
        Town.RecipeQuote recipe;
        string craftResult;
        float craftedUntil;

        void ResetCraft()
        {
            metalwork=false;
            ChooseRecipe(Gear.Pickaxe);
            recipeDetail=false;
        }

        void ChooseRecipe(Gear tool)
        {
            recipe=town.Quote(tool);
            recipeDetail=true;
            craftResult="";
        }

        void Forge(float x,float y,float width)
        {
            float half=width/2-3;
            if(Button(x,y,half,"Recipes",!metalwork))
            {
                metalwork=false;
                ChooseRecipe(recipe.Tool);
                recipeDetail=false;
            }
            if(Button(x+half+6,y,half,"Metalwork",metalwork)) metalwork=true;
            if(metalwork) Metalwork(x,y+53,width);
            else
            {
                float left=narrow ? width : 234;
                if(!narrow || !recipeDetail)
                {
                    RecipeRow(x,y+55,left,Gear.Pickaxe);
                    RecipeRow(x,y+141,left,Gear.Axe);
                    RecipeRow(x,y+227,left,Gear.Hammer);
                    if(narrow) Label(x,y+316,width,48,"Choose a tool to see its cost.",16);
                }
                if(!narrow) Box(new Rect(x+left+7,y+59,1,306),Brass,0);
                if(!narrow || recipeDetail)
                    RecipeDetails(narrow ? x : x+left+15,y+50,narrow ? width : width-left-15);
            }
            if(Button(x,y+377,width,"Back to pack")) Open(Panel.Pack);
        }

        void RecipeRow(float x,float y,float width,Gear tool)
        {
            var cost=town.Quote(tool);
            string state=cost.Reserved ? "Timber reserved" :
                cost.MissingPlanks+cost.MissingStone>0 ? "Needs supplies" :
                !cost.HasRoom ? "Pack full" : !cost.AtStation ? "At the forge" : "Ready";
            Well(new Rect(x,y+13,50,50),Walnut,(int)tool);
            ItemPicture(new PackSlot {Tool=tool,Count=1},x+4,y+17,42);
            if(Button(x+52,y,width-52,tool+"\n"+state,!narrow && recipe.Tool==tool,true,17,76))
                ChooseRecipe(tool);
        }

        void RecipeDetails(float x,float y,float width)
        {
            var tool=recipe.Tool;
            string use=tool==Gear.Axe ? "Fell firs faster" : tool==Gear.Pickaxe ? "Mine ore at a quarry" : "Speed up building work";
            Label(x,y,width,34,tool+"   ·   Hall forge",21,true,Gold);
            Label(x,y+32,width,28,use,16);
            Inlay(x+5,y+65,width-10);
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
            Inlay(x+5,y+168,width-10);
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
            if(narrow)
            {
                if(Button(x,y+274,width,"All recipes",size:16)) recipeDetail=false;
            }
            else Label(x,y+275,width,40,"Withdraw chest supplies before crafting.",15);
        }

        void Metalwork(float x,float y,float width)
        {
            Worker w=town.Workers[town.Controlled];
            float half=width/2-3;
            Label(x,y,width,35,$"Hall   ·   {town.Ore} ore   ·   {town.Iron} iron   ·   {town.Available(Good.Log)} logs",16,true,Gold);
            if(Button(x,y+41,half,$"Unload {w.Ore} ore",false,town.AtHall && w.Ore>0,16)) town.UnloadOre();
            if(Button(x+half+6,y+41,half,"Smelt iron",false,town.AtHall && town.Ore>=2 && town.Available(Good.Log)>0,16)) town.Refine();
            Label(x,y+90,width,30,"2 ore + 1 hall log makes 1 iron",15);
            Inlay(x+6,y+130,width-12);
            string active=w.Gear==Gear.None ? "Craft a tool to equip it" : ItemName(w.Slots[w.Equipped])+" equipped";
            if(w.Gear!=Gear.None)
            {
                Well(new Rect(x+5,y+139,46,46),Moss,w.Equipped);
                ItemPicture(w.Slots[w.Equipped],x+9,y+143,38);
            }
            Label(x,y+143,width,40,active,18,true,Gold);
            if(w.Gear==Gear.Lantern) Label(x,y+191,width,43,"The lantern cannot be reforged.",15);
            else if(w.Gear!=Gear.None)
            {
                if(Button(x,y+191,half,w.IronTool?"Upgraded":"Upgrade · 1 iron",true,town.AtHall && !w.IronTool && town.Iron>0,15)) town.Upgrade();
                if(Button(x+half+6,y+191,half,"Recycle tool",false,town.AtHall,15)) town.Recycle();
            }
            else Label(x,y+191,width,43,"Tap a tool in your pack to switch.",15);
            if(!town.AtHall) WalkToStores(x,y+262,width);
            else Label(x,y+253,width,50,"Recycling returns materials to the hall.",15);
        }

        void Mine(float x,float y,float width)
        {
            Worker w=town.Workers[town.Controlled];
            int logs=w.Count(Good.Log);
            Label(x,y,width,35,$"Pack {w.Packed} / {Town.PackSize}   ·   {w.Ore} ore   ·   {logs} logs",17,true,Gold);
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
            string detail=busy?(chip?"Chipping one piece…":"Breaking ore…") :
                leftInSeam==0?"Seam exhausted" :
                w.OreRoom==0?"Pack full" :
                chip?(leftInSeam<town.Depth?"Only fragments remain":"Too little space for a full haul") :
                town.Depth==3?"Lowest level reached":"Each descent uses one packed log";
            Label(x,y+235,width,36,detail,15,true,Gold);
            if(busy) Box(new Rect(x+6,y+269,(width-12)*(1f-(float)town.MiningTicks/town.MiningDuration),4),Gold,2);
            if(chip)
            {
                if(Button(x,y+282,width,$"Chip 1 ore · {town.MiningDuration/(20f*SimulationClock.ClockRate):0.##} s",true,town.CanChip)) town.ChipOre();
            }
            else if(Button(x,y+282,width,$"Mine {town.Depth} ore · {town.MiningDuration/(20f*SimulationClock.ClockRate):0.##} s",true,town.CanMine)) town.MineOre();
            float half=width/2-3;
            if(Button(x,y+336,half,"Descend · 1 log",false,!busy && logs>0 && town.Depth<3,16)) town.Descend();
            if(Button(x+half+6,y+336,half,"Surface")) { Back(); return; }
            Label(x,y+384,width,36,busy?"Leaving stops this swing.":"Return to the hall to smelt ore.",15);
        }
    }
}
