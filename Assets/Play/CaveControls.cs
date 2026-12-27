using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool offeringWager;
        float bountyUntil;
        void BeginExpedition(bool fromMap=false)
        {
            if(!(fromMap ? town.EnterMappedCave() : town.EnterCave())) return;
            overview=false;
            ShowExpedition(false);
            Save();
        }

        void ShowExpedition(bool restoring)
        {
            offeringWager=false;
            bountyUntil=0;
            Deselect();
            Open(Panel.Cave);
            // Never start a fight on fast-forward or take a hit during restore.
            speed=1;
            paused=restoring;
            town.Cave.PreviousX=town.Cave.X;
            town.Cave.PreviousZ=town.Cave.Z;
            world.ShowCave(town.Workers[town.Adventurer]);
            world.CaveFrame(town.Cave,0,reduced);
        }

        void EndExpedition()
        {
            bool lost=town.Cave.Trial==TrollCave.Challenge.Fighting ||
                (town.Cave.Defeated && town.Cave.Trial==TrollCave.Challenge.Lost && !town.Cave.ChestOpen);
            town.LeaveCave();
            world.HideCave();
            Map();
            if(town.Cave.FromMap) Village();
            if(town.Cave.Defeated)
            {
                var hero=town.Workers[town.Adventurer];
                world.Focus(hero.X,hero.Z);
            }
            paused=false;
            if(Save()) Notice(town.Cave.Defeated ?
                (town.SoloJourney && !town.HasStop ? "Back in the meadow" : "Back at base")+" · Pack safe"+(lost ? " · 6 in chest" : "") :
                lost ? "6 coins remain in the chest" :
                town.Cave.ChestOpen ? "Troll cave cleared" :
                town.Cave.FromMap ? "Back in the valley · Progress saved" : "Back at the arch · Progress saved");
        }

        void CaveTap(Vector2 point)
        {
            if(paused) return;
            var ground=world.CaveGround(point);
            if((Mathf.Abs(ground.x-CaveTrail.ChestX)<1.02f && Mathf.Abs(ground.y-CaveTrail.ChestZ)<1.02f) ||
               Vector2.Distance(point,world.CavePixel(CaveTrail.ChestX,CaveTrail.ChestZ))<24*scale)
                town.CaveMove(CaveTrail.ChestX,CaveTrail.ChestZ+1f);
            else town.CaveMove(ground.x,ground.y);
        }

        void UseSpearOrCollect()
        {
            if(paused || offeringWager) return;
            int coins=town.Coins;
            if(!town.CaveAction()) return;
            if(town.Coins>coins && !town.Cave.AtVault) bountyUntil=Time.unscaledTime+2;
            else bountyUntil=0;
            if(town.Cave.Thrust==0 || town.Cave.Enemy==null || town.Coins!=coins) Save();
        }

        void WakeWarden()
        {
            if(paused || !offeringWager || !town.ChallengeVault()) return;
            offeringWager=false;
            Save();
        }

        void CaveMeter(float x,string label,int amount,Color fill)
        {
            Label(x,48,166,21,label+"  "+amount,14,true);
            Box(new Rect(x,70,166,6),Ink,3);
            if(amount>0) Box(new Rect(x,70,1.66f*amount,6),fill,3);
        }

        void CaveHud()
        {
            var c=town.Cave;
            float x=(W-374)/2,y=H-76;
            bool showHealth=c.Danger || c.Health<100;
            float hintY=showHealth ? 86 : 56;
            HudPanel(x,4,374,showHealth ? 80 : 50);
            if(Button(x+6,7,82,"Retreat",size:15)) { EndExpedition(); return; }
            Label(x+90,8,194,41,c.Name,19,true,Gold);
            if(Button(x+286,7,82,paused ? "Resume" : "Pause",size:15)) paused=!paused;
            if(showHealth) CaveMeter(x+104,"Health",c.Health,new Color32(220,108,88,255));

            WalkControls();
            var enemy=c.Enemy;
            var ore=c.VeinOre;
            bool vein=enemy==null && c.Outcrop>=0;
            Worker hero=town.Workers[town.Adventurer];
            bool full=enemy==null && !c.AtVault && c.Ore!=null && town.Workers[town.Adventurer].OreRoom<2;
            string hint=paused ? "Paused · Resume when ready" :
                vein ? c.ExtractionTicks>0 ? $"Mining {ore} · Move to stop" :
                hero.Gear!=Gear.Pickaxe ? $"{ore} · Equip a pickaxe before entering" :
                hero.Room(ore)<2 ? $"Free space for two {ore} ore" : $"{ore} vein · {town.CaveYield} ore" :
                full ? "Pack full · You can return for ore" : c.Hint;
            if(!c.CanChallenge || paused) offeringWager=false;
            if(enemy!=null && !paused) hint=$"{enemy.Name} {enemy.Health}/{enemy.Maximum}   ·   "+hint;
            else if(!paused && !c.AtVault && !c.NearSpring && Time.unscaledTime<bountyUntil) hint="Spider bounty · +3 coins";
            HudPanel(x,hintY,374,32);
            Label(x,hintY,374,31,hint,15,true,enemy?.Windup>0 ? new Color32(255,172,140,255) : Cream);
            float right=W-14;
            if(vein)
            {
                if(Button(right-144,y,144,c.ExtractionTicks>0 ? "Mining…" : "Mine "+ore.ToString().ToLowerInvariant(),true,
                    !paused && c.Ready && hero.Gear==Gear.Pickaxe && hero.Room(ore)>=2,17,58))
                    town.MineCaveOre();
                return;
            }
            if(c.CanChallenge && !paused)
            {
                if(offeringWager)
                {
                    HudPanel(right-218,y-84,218,78);
                    Label(right-216,y-81,214,24,"Wake the vault warden?",16,true,Gold);
                    Label(right-216,y-57,214,24,"Win · 24 coins",15,true);
                    Label(right-216,y-35,214,24,"Fall or retreat · 6 coins",15,true);
                    if(Button(right-210,y,92,"Cancel",false,true,16,58)) offeringWager=false;
                    else if(Button(right-110,y,110,"Risk 6",true,true,17,58)) WakeWarden();
                }
                else
                {
                    if(Button(right-214,y,111,"Challenge",false,true,16,58)) offeringWager=true;
                    else if(Button(right-96,y,96,"Take 12",true,true,16,58)) UseSpearOrCollect();
                }
                return;
            }
            if(enemy!=null)
            {
                if(Button(right-207,y,94,Input.touchSupported ? "Guard" : "Guard G",false,
                    !paused && town.CanCaveGuard,16,58)) town.CaveGuard();
            }
            if(c.Ore!=null && enemy==null && !c.AtVault && Button(right-112,y,112,"Take ore",true,!paused && !full && c.Ready,17,58))
            {
                if(town.TakeCaveOre()) Save();
            }
            else if(enemy!=null || c.AtVault || c.NearSpring)
            {
                string action=c.ActionLabel;
                if(enemy!=null && !Input.touchSupported) action+=" F";
                if(Button(right-106,y,106,action,true,!paused && c.CanUse,16,58)) UseSpearOrCollect();
            }
        }
    }
}
