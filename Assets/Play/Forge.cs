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
            Label(x,y+81,width,38,"2 ore + 1 hall log makes 1 iron",16);
            Box(new Rect(x+6,y+123,width-12,1),Brass,0);
            if(w.Gear==Gear.None)
            {
                void Recipe(Gear tool,int row,string effect)
                {
                    float top=y+134+row*64;
                    if(Button(x,top,half,"Craft "+tool.ToString().ToLowerInvariant(),false,town.CanEquip(tool),16)) town.Equip(tool);
                    Label(x+half+4,top-5,half,55,(tool==Gear.Hammer?"2 planks":"1 plank + 1 stone")+"\n"+effect,15,true,Gold);
                }
                Recipe(Gear.Pickaxe,0,"Mine ore");
                Recipe(Gear.Axe,1,"Fell in two strikes");
                Recipe(Gear.Hammer,2,"Build in 4 seconds");
            }
            else
            {
                Label(x,y+132,width,35,(w.IronTool?"Iron ":"")+w.Gear+" equipped",20,true,Gold);
                string benefit=w.Gear==Gear.Axe?"Fell in one strike":w.Gear==Gear.Hammer?"Build in 3 seconds":"Mine twice as fast";
                Label(x,y+168,width,32,(w.IronTool?"":"Iron upgrade · ")+benefit,16);
                if(Button(x,y+205,width,w.IronTool?"Fully upgraded":"Upgrade for 1 iron",true,town.AtHall && !w.IronTool && town.Iron>0)) town.Upgrade();
                if(Button(x,y+261,width,"Return tool materials to hall",false,town.AtHall)) town.Recycle();
            }
            if(town.AtHall)
            {
                Label(x,y+324,width,53,$"Spare planks {town.SparePlanks}   ·   Hall stone {town.Available(Good.Stone)}\nCrafting uses packed supplies first.",15);
                if(Button(x,y+377,width,"Back to pack")) Back();
            }
            else
            {
                Label(x,y+325,width,48,"Visit the hall to work at the forge.",16);
                if(Button(x,y+377,width,"Walk to the hall",true))
                {
                    Map(); Choose(PlotKind.Walk); Notice(town.MoveTo(0,1));
                }
            }
        }

        void Mine(float x,float y,float width)
        {
            Worker w=town.Workers[town.Controlled];
            int logs=w.Pack[(int)Good.Log];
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
                w.Packed==Town.PackSize?"Pack full" :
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
