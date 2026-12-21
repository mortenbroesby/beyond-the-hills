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
            var c=town.Cave;
            var ground=world.CaveGround(point);
            // A tap on an upright arch projects behind its base. Walk to the sill.
            bool At(float x,float z) => Vector2.Distance(point,world.CavePixel(x,z))<36*scale;
            if(At(0,c.DoorZ)) town.CaveMove(0,c.DoorZ);
            else if(c.Room is TrollCave.Fork or TrollCave.Spring && At(-2.5f,0))
                town.CaveMove(-2.5f,0);
            else town.CaveMove(ground.x,ground.y);
        }

        void UseSpearOrCollect()
        {
            if(paused || !town.CaveAction()) return;
            var c=town.Cave;
            if(c.TrollHealth==0 || c.Thrust==0) Save();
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
            float x=(W-374)/2,y=H-140;
            HudPanel(x,4,374,80);
            if(Button(x+6,7,82,"Retreat",size:15)) { EndExpedition(); return; }
            Label(x+90,8,194,41,c.Name,19,true,Gold);
            if(Button(x+286,7,82,paused ? "Resume" : "Pause",size:15)) paused=!paused;
            CaveMeter(x+14,"Health",c.Health,new Color32(220,108,88,255));
            CaveMeter(x+194,"Stamina",c.Stamina,new Color32(112,189,145,255));

            bool fighting=c.TrollHealth>0;
            bool full=c.OreWaiting && town.Workers[town.Adventurer].OreRoom<2;
            bool ready=!paused && c.Thrust==0 && c.Guard==0;
            string hint=paused ? "Paused · Resume when ready" :
                full && c.NearTroll ? "Pack full · You can return for ore" : c.Hint;
            HudPanel(x,y,374,134);
            Label(x+6,y+5,362,28,fighting ? $"Cave troll   ·   {c.TrollHealth} / 3" :
                c.AtChest ? "Treasure claimed" : c.OreWaiting ? "Troll defeated" :
                c.Room==TrollCave.Vault ? "Treasure chest" : "Tap the cave floor to move",17,true,Gold);
            Label(x+6,y+34,362,32,hint,17,true,c.Windup>0 && c.Guard==0 ? new Color32(255,175,143,255) : Cream);
            if(fighting && Button(x+9,y+74,126,"Guard",false,ready && c.Stamina>=20,18,50))
                town.CaveGuard();
            bool pair=fighting || c.OreWaiting;
            if(c.OreWaiting && Button(x+9,y+74,126,"Take ore",true,ready && !full && c.NearTroll,17,50))
            {
                if(town.TakeCaveOre()) Save();
                return;
            }
            float actionX=x+(pair ? 143 : 9),width=pair ? 222 : 356;
            if(c.AtChest)
            {
                if(Button(actionX,y+74,width,"Return to the valley",true,!paused,17,50)) EndExpedition();
            }
            else if(Button(actionX,y+74,width,c.ActionLabel,true,!paused && c.CanUse,18,50)) UseSpearOrCollect();
        }
    }
}
