using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void Forge(float x,float y,float width)
        {
            Worker w=town.Workers[town.Controlled];
            float half=width/2-3;
            Label(x,y,width,32,$"Hall   ·   {town.Ore} ore   ·   {town.Iron} iron   ·   {town.Available(Good.Log)} logs",16,true,Gold);
            if(Button(x,y+35,half,$"Unload {w.Ore} ore",false,town.AtHall && w.Ore>0,16)) town.UnloadOre();
            if(Button(x+half+6,y+35,half,"Smelt iron",false,town.AtHall && town.Ore>=2 && town.Available(Good.Log)>0,16)) town.Refine();
            Label(x,y+80,width,26,"2 ore + 1 hall log makes 1 iron",15);
            void Recipe(Gear tool,int row)
            {
                float top=y+109+row*49;
                ItemPicture(new PackSlot {Tool=tool,Count=1},x+1,top+2,38);
                Label(x+40,top,half-38,43,tool==Gear.Hammer?"2 planks":"1 plank + 1 stone",15);
                if(Button(x+half+6,top,half,"Craft "+tool.ToString().ToLowerInvariant(),false,town.CanEquip(tool),16))
                    town.Equip(tool);
            }
            Recipe(Gear.Pickaxe,0);
            Recipe(Gear.Axe,1);
            Recipe(Gear.Hammer,2);
            Box(new Rect(x+6,y+258,width-12,1),Brass,0);
            string active=w.Gear==Gear.None ? "Craft a tool to equip it" : ItemName(w.Slots[w.Equipped])+" equipped";
            Label(x,y+261,width,32,active,18,true,Gold);
            if(w.Gear!=Gear.None)
            {
                if(Button(x,y+295,half,w.IronTool?"Upgraded":"Upgrade · 1 iron",true,town.AtHall && !w.IronTool && town.Iron>0,15)) town.Upgrade();
                if(Button(x+half+6,y+295,half,"Recycle tool",false,town.AtHall,15)) town.Recycle();
            }
            else Label(x,y+294,width,43,"Keep several tools. Tap one in your pack to switch.",15);
            if(town.AtHall)
            {
                int planks=town.SparePlanks+w.Count(Good.Plank), stone=town.Available(Good.Stone)+w.Count(Good.Stone);
                Label(x,y+341,width,34,$"{planks} planks · {stone} stone · Uses pack first",15);
                if(Button(x,y+377,width,"Back to pack")) Back();
            }
            else WalkToStores(x,y+377,width);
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
                if(Button(x,y+282,width,$"Chip 1 ore · {town.MiningDuration/20f:0.##} s",true,town.CanChip)) town.ChipOre();
            }
            else if(Button(x,y+282,width,$"Mine {town.Depth} ore · {town.MiningDuration/20f:0.##} s",true,town.CanMine)) town.MineOre();
            float half=width/2-3;
            if(Button(x,y+336,half,"Descend · 1 log",false,!busy && logs>0 && town.Depth<3,16)) town.Descend();
            if(Button(x+half+6,y+336,half,"Surface")) { Back(); return; }
            Label(x,y+384,width,36,busy?"Leaving stops this swing.":"Return to the hall to smelt ore.",15);
        }
    }
}
