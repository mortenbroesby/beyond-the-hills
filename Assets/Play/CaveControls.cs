using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void BeginExpedition()
        {
            if(!town.EnterCave()) return;
            ShowExpedition(false);
            Save();
        }

        void ShowExpedition(bool restoring)
        {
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
            town.LeaveCave();
            world.HideCave();
            Map();
            paused=false;
            if(Save()) Notice(town.Cave.Defeated ? "Driven back · Your pack is safe" :
                town.Cave.ChestOpen ? "Troll cave cleared" : "Back at the arch · Progress saved");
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
            if(paused || !town.CaveAction()) return;
            if(town.Cave.Thrust==0 || town.Cave.Enemy==null) Save();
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
            HudPanel(x,4,374,80);
            if(Button(x+6,7,82,"Retreat",size:15)) { EndExpedition(); return; }
            Label(x+90,8,194,41,c.Name,19,true,Gold);
            if(Button(x+286,7,82,paused ? "Resume" : "Pause",size:15)) paused=!paused;
            CaveMeter(x+14,"Health",c.Health,new Color32(220,108,88,255));
            CaveMeter(x+194,"Stamina",c.Stamina,new Color32(112,189,145,255));

            WalkControls();
            var enemy=c.Enemy;
            bool full=c.Ore!=null && town.Workers[town.Adventurer].OreRoom<2;
            string hint=paused ? "Paused · Resume when ready" :
                full ? "Pack full · You can return for ore" : c.Hint;
            if(enemy!=null && !paused) hint=$"Troll {enemy.Health}/3   ·   "+hint;
            HudPanel(x,86,374,32);
            Label(x,86,374,31,hint,15,true,enemy?.Windup>0 ? new Color32(255,172,140,255) : Cream);
            float right=W-14;
            if(enemy!=null)
            {
                if(Button(right-207,y,94,Input.touchSupported ? "Guard" : "Guard G",false,
                    !paused && c.Ready && c.Stamina>=20,16,58)) town.CaveGuard();
            }
            if(c.Ore!=null && Button(right-112,y,112,"Take ore",true,!paused && !full && c.Ready,17,58))
            {
                if(town.TakeCaveOre()) Save();
            }
            else if(c.Ore==null && (enemy!=null || c.NearChest || c.NearSpring))
            {
                string action=c.ActionLabel;
                if(enemy!=null && !Input.touchSupported) action+=" F";
                if(Button(right-106,y,106,action,true,!paused && c.CanUse,16,58)) UseSpearOrCollect();
            }
        }
    }
}
