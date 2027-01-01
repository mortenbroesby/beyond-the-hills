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
            if(Button(SatinTarget(x+8,top+8,92,42),"Return home",size:14)) { EndExpedition(); return; }
            if(Button(SatinTarget(x+width-78,top+8,70,42),paused ? "Resume" : "Pause",size:15)) paused=!paused;
            if(Time.unscaledTime<mineMessageUntil)
                Label(x+106,top+4,width-190,50,mineMessage,15,true,Cream);
            else
            {
                Label(x+106,top+3,width-190,26,c.Name,16,true,Gold,titleFont);
                Label(x+106,top+29,width-190,24,$"Level {c.Level+1}/{GemMine.Levels}   ·   {c.FoundCount}/{GemMine.Levels} gems",14,true,Cream);
            }
            fieldKit=DockLeft<=150;
            if(fieldKit) KitFrame();
            else HudPanel(DockLeft,H-80,DockWidth,73);
            WalkControls();
            if(DockCommands(out var hit)) return;

            bool cover=c.NearDown && c.Covered;
            bool mining=cover || c.Outcrop>=0;
            bool tool=town.Workers[town.Adventurer].Gear==Gear.Pickaxe;
            bool gem=c.VeinGem>=0;
            string action=cover ? "Break rock" : gem ? "Mine "+GemMine.GemNames[c.VeinGem].ToLowerInvariant() :
                mining ? "Mine "+c.VeinOre.ToString().ToLowerInvariant() :
                c.NearDown ? "Climb down" : null;
            bool shop=c.AtShop;
            bool explore=!shop && action==null;
            bool working=c.ExtractionTicks>0;
            bool enabled=explore || !paused && (shop ? c.CanVisitShop : c.Ready && (!mining || town.CaveYield>0));
            string caption=shop ? "Open red door" : explore ? "Gallery map" : working ? "Mining…" : action;
            string hint=shop ? "Mosgrim’s seed shop" : explore ? "Field kit" :
                !mining ? "Down to level "+(c.Level+2) :
                working ? "Move to stop" : !tool ? (cover || gem ? "Borrowed pick" : "Equip pick on surface") :
                town.CaveYield==0 ? "Make room for 2 ore" : cover ? "Uncover ladder" :
                gem ? "Gem pouch" : "+"+town.CaveYield+" ore";
            if(fieldKit)
            {
                float span=DockWidth-84;
                var icon=shop ? MarkArt.Door : explore ? MarkArt.Compass : mining ? MarkArt.Pickaxe : MarkArt.Mine;
                string verb=shop ? "Open" : explore ? "Map" : working ? "Mining…" : cover ? "Break" : mining ? "Mine" : "Climb";
                if(explore) Label(DockLeft,WalkingRow,span,54,hint,18,true,Gold,titleFont);
                else
                {
                    string subject=shop ? "Red door" : cover ? "Loose rock" : gem ? GemMine.GemNames[c.VeinGem] :
                        mining ? c.VeinOre.ToString() : "Ladder";
                    Label(DockLeft,WalkingRow,span,26,subject,16,true,Gold);
                    Label(DockLeft,WalkingRow+25,span,29,hint,14,false,Cream);
                }
                KitMedallion(hit,enabled);
                if(gem && !cover) GemIcon(c.VeinGem,hit.center.x,hit.y+27,42,true);
                else ActionIcon(hit.center.x-22,hit.y+5,44,icon);
                Label(hit.x,hit.y+44,hit.width,21,verb,enabled ? 16 : 14,true,enabled ? Ink : Cream,titleFont);
            }
            else
            {
                ActionPlate(hit,enabled && hit.Contains(pointer),enabled);
                Label(hit.x,hit.y+3,hit.width,28,caption,17,true,enabled ? Ink : Cream,titleFont);
                Label(hit.x,hit.y+31,hit.width,23,hint,14,false,enabled ? Ink : Cream);
            }
            if(working)
            {
                float progress=1f-(float)c.ExtractionTicks/town.MiningDuration;
                var bar=fieldKit ? new Rect(DockLeft,H-84,DockWidth-84,4) : new Rect(hit.x+10,hit.yMax-7,hit.width-20,4);
                Box(bar,Ink,2);
                bar.width*=progress;
                Box(bar,Gold,2);
            }
            if(!enabled || !ActionAt(hit,caption)) return;
            if(explore) InspectMine(MinePage.Chart);
            else MineAction();
        }
    }
}
