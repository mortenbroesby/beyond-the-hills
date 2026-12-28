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
            if(Save()) Notice("Back at the arch · Progress saved");
        }

        void MineAction()
        {
            var c=town.Cave;
            if(paused || !c.Ready) return;
            mineMessageUntil=0;
            if(c.Outcrop>=0 || c.NearDown && c.Covered)
            {
                town.MineCaveOre();
                return;
            }
            if(c.NearDown ? town.DescendMine() : c.NearUp && town.AscendMine())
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
            float x=(W-374)/2;
            HudPanel(x,4,374,76);
            if(Button(x+6,10,82,"Leave",size:16)) { EndExpedition(); return; }
            Label(x+88,8,198,42,c.Name,18,true,Gold);
            if(Button(x+286,10,82,paused ? "Resume" : "Pause",size:15)) paused=!paused;
            string heading="Level "+(c.Level+1)+" / "+GemMine.Levels+"     ·     "+c.FoundCount+" / "+GemMine.Levels+" gems";
            Label(x+4,51,366,25,paused ? "Paused" : Time.unscaledTime<mineMessageUntil ? mineMessage : heading,15,true,Cream);
            WalkControls();

            bool cover=c.NearDown && c.Covered;
            bool mining=cover || c.Outcrop>=0;
            bool tool=town.Workers[town.Adventurer].Gear==Gear.Pickaxe;
            bool gem=c.VeinGem>=0;
            string action=cover ? "Break rock" : gem ? "Mine "+GemMine.GemNames[c.VeinGem].ToLowerInvariant() :
                mining ? "Mine "+c.VeinOre.ToString().ToLowerInvariant() :
                c.NearDown ? "Climb down" : c.NearUp && c.Level>0 ? "Climb up" : null;
            if(action==null) return;
            float left=W-218,y=H-104;
            HudPanel(left,y,210,96);
            string hint=!mining ? (c.NearDown ? "Down to level "+(c.Level+2) : "Up to level "+c.Level) :
                c.ExtractionTicks>0 ? "Move to stop" : !tool ? (cover || gem ? "Borrowed pick" : "Equip a pickaxe outside") :
                town.CaveYield==0 ? "Make room in your pack" : cover ? "Loose stone" :
                gem ? "Gem pouch" : "+"+town.CaveYield+" ore";
            Label(left+4,y+3,202,31,hint,15,true,Gold);
            if(Button(left+7,y+35,196,c.ExtractionTicks>0 ? "Mining…" : action,true,
                !paused && c.Ready && (!mining || town.CaveYield>0),17,54)) MineAction();
        }
    }
}
