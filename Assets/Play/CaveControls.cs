using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        string mineMessage;
        float mineMessageUntil;

        void BeginExpedition()
        {
            if(!town.EnterCave()) return;
            overview=false;
            ShowExpedition(false);
            Save();
        }

        void ShowExpedition(bool restoring)
        {
            Deselect();
            Open(Panel.Cave);
            speed=1;
            paused=restoring;
            mineMessageUntil=0;
            town.Cave.PreviousX=town.Cave.X;
            town.Cave.PreviousZ=town.Cave.Z;
            world.ShowCave(town.Workers[town.Adventurer]);
            world.CaveFrame(town.Cave,0,reduced);
        }

        void EndExpedition()
        {
            town.LeaveCave();
            world.HideCave();
            Map();
            paused=false;
            world.Refresh(0,true);
            FocusResident(true);
            Notice(Save() ? "Home · Progress saved" : "Home · Could not save");
        }

        void MineAction()
        {
            var c=town.Cave;
            if(paused || !c.Ready) return;
            mineMessageUntil=0;
            if(c.CanVisitShop) { OpenRedDoor(); return; }
            if(c.Outcrop>=0 || c.NearDown && c.Covered)
            {
                town.MineCaveOre();
                return;
            }
            if(town.DescendMine())
            {
                world.CaveFrame(c,0,reduced);
                Save();
            }
        }

        void FinishExtraction(int level,int seam)
        {
            var c=town.Cave;
            if(!c.Active || c.Level!=level || c.ExtractionTicks!=0) return;
            if(seam<0)
            {
                if(c.Covered) return;
                mineMessage="A ladder under the rock!";
            }
            else
            {
                if(!c.Mined(seam)) return;
                var deposit=c.Floor.Deposits[seam];
                mineMessage=deposit.gem<0 ? deposit.ore+" added to pack" :
                    GemMine.GemNames[deposit.gem]+" · "+c.FoundCount+" / "+GemMine.Levels+" discovered";
            }
            mineMessageUntil=Time.unscaledTime+3;
            Save();
        }

        void CaveHud()
        {
            var c=town.Cave;
            TrailHeader();
            if(panel!=Panel.Cave) return;
            bool wide=W>=850;
            float width=wide ? Mathf.Min(510,W-460) : Mathf.Min(W-16,470),x=(W-width)/2,top=wide ? 6 : 71;
            Outline(new Rect(x,top,width,58),FjordInk,Brass,14,1);
            if(Button(x+6,top+7,96,"Return home",size:14)) { EndExpedition(); return; }
            if(Button(x+width-80,top+7,74,paused ? "Resume" : "Pause",size:15)) paused=!paused;
            if(Time.unscaledTime<mineMessageUntil)
                Label(x+106,top+4,width-190,50,mineMessage,15,true,Cream);
            else
            {
                Label(x+106,top+3,width-190,26,c.Name,16,true,Gold,titleFont);
                Label(x+106,top+29,width-190,24,$"Level {c.Level+1}/{GemMine.Levels}   ·   {c.FoundCount}/{GemMine.Levels} gems",14,true,Cream);
            }
            WalkControls();

            bool cover=c.NearDown && c.Covered;
            bool mining=cover || c.Outcrop>=0;
            bool tool=town.Workers[town.Adventurer].Gear==Gear.Pickaxe;
            bool gem=c.VeinGem>=0;
            string action=cover ? "Break rock" : gem ? "Mine "+GemMine.GemNames[c.VeinGem].ToLowerInvariant() :
                mining ? "Mine "+c.VeinOre.ToString().ToLowerInvariant() :
                c.NearDown ? "Climb down" : null;
            float left=W-244,y=H-112;
            if(c.AtShop)
            {
                HudPanel(left,y,236,104);
                Label(left+8,y+4,220,38,"Mosgrim’s seed shop",16,true,Gold);
                if(Button(left+8,y+43,220,"Open red door",true,!paused && c.CanVisitShop,17,54)) MineAction();
                return;
            }
            if(action==null) return;
            HudPanel(left,y,236,104);
            string hint=!mining ? "Down to level "+(c.Level+2) :
                c.ExtractionTicks>0 ? "Move to stop" : !tool ? (cover || gem ? "Borrowed pick" : "Equip a pickaxe outside") :
                town.CaveYield==0 ? "Make room in your pack" : cover ? "Loose stone" :
                gem ? "Gem pouch" : "+"+town.CaveYield+" ore";
            if(gem && !cover) GemIcon(c.VeinGem,left+24,y+23,34,true);
            else ActionIcon(left+8,y+7,32,mining ? MarkArt.Pickaxe : MarkArt.Mine);
            Label(left+41,y+4,188,38,hint,15,true,Gold);
            if(c.ExtractionTicks>0)
            {
                float progress=1f-(float)c.ExtractionTicks/town.MiningDuration;
                Box(new Rect(left+17,y+40,202,3),Moss,1);
                Box(new Rect(left+17,y+40,202*progress,3),Gold,1);
            }
            if(Button(left+8,y+43,220,c.ExtractionTicks>0 ? "Mining…" : action,true,
                !paused && c.Ready && (!mining || town.CaveYield>0),17,54)) MineAction();
        }
    }
}
