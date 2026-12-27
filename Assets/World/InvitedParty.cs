using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        static readonly Color Dun=Dye(0xd7a35e), DunMane=Dye(0x483126), LeatherTrace=Dye(0x723824);

        // A dun pony with a pale muzzle, a clipped two-tone mane and red collar.
        // +Z is the direction of travel. The shoulders and hips cover the leg pivots.
        internal Mesh TrailPony()
        {
            void Coat(float y,float z,float w,float h,float d,Color c,float pitch=0) =>
                Nodule(new Vector3(0,y,z),new Vector3(w,h,d),c,Quaternion.Euler(pitch,0,0));
            Coat(.684f,0,.207f,.221f,.43f,Dun);
            Coat(.693f,-.265f,.209f,.222f,.216f,Dun);
            Coat(.688f,.25f,.186f,.217f,.21f,Dun);
            Coat(.891f,.335f,.124f,.317f,.15f,Dun,28);
            Coat(.895f,.225f,.074f,.304f,.077f,Trim,30);
            Coat(.913f,.197f,.041f,.305f,.067f,DunMane,30);
            Coat(1.055f,.532f,.125f,.14f,.168f,Dun,34);
            Coat(.984f,.634f,.097f,.104f,.152f,Dun,35);
            Coat(.934f,.705f,.098f,.084f,.094f,Heart,30);
            Coat(1.113f,.625f,.029f,.026f,.103f,Trim,39);
            Coat(.579f,-.494f,.061f,.247f,.055f,DunMane,17);
            Coat(.37f,-.562f,.07f,.136f,.046f,DunMane,13);
            for(int side=-1;side<=1;side+=2)
            {
                Nodule(new Vector3(.076f*side,1.204f,.457f),new Vector3(.033f,.09f,.042f),Dun,lean:-side*14);
                Nodule(new Vector3(.081f*side,1.217f,.484f),new Vector3(.022f,.055f,.018f),DunMane,lean:-side*14);
                Nodule(new Vector3(.114f*side,1.062f,.583f),new Vector3(.016f,.026f,.026f),Iron);
                Nodule(new Vector3(.127f*side,1.071f,.593f),Vector3.one*.008f,Trim);
                Nodule(new Vector3(.07f*side,.948f,.761f),Vector3.one*.017f,DunMane);
                var bit=new Vector3(.104f*side,.944f,.67f);
                Beam(bit,new Vector3(.121f*side,1.13f,.46f),.021f,LeatherTrace);
                Beam(bit,new Vector3(.075f*side,1.058f,.695f),.019f,LeatherTrace);
                Nodule(bit,Vector3.one*.025f,Gold);
                var latch=new Vector3(.21f*side,.681f,.197f);
                Beam(latch,new Vector3(.144f*side,.975f,.231f),.054f,Red);
                Beam(latch,new Vector3(.143f*side,.521f,.255f),.051f,LeatherTrace);
                Beam(latch,new Vector3(.245f*side,.535f,.093f),.032f,LeatherTrace);
                Nodule(latch,Vector3.one*.039f,Gold);
                Beam(new Vector3(.178f*side,.794f,-.122f),new Vector3(.209f*side,.628f,-.11f),.04f,LeatherTrace);
            }
            Beam(new Vector3(-.075f,1.058f,.695f),new Vector3(.075f,1.058f,.695f),.02f,LeatherTrace);
            Coat(.895f,-.08f,.167f,.034f,.133f,Red);
            return Join("Dun pony and breast collar");
        }

        // Unit segments point down. The posed length runs between the two joints.
        internal Mesh TrailLeg(bool lower)
        {
            if(lower)
            {
                Log(Vector3.zero,Vector3.down,.036f,DunMane,DunMane);
                Nodule(new Vector3(0,-.82f,0),new Vector3(.049f,.216f,.044f),Trim);
                Nodule(new Vector3(0,-1,0),new Vector3(.056f,.2f,.07f),Iron);
            }
            else
            {
                Nodule(new Vector3(0,-.32f,0),new Vector3(.081f,.62f,.108f),Dun);
                Nodule(new Vector3(0,-.81f,0),new Vector3(.049f,.36f,.052f),Bark);
            }
            return Join(lower ? "White sock and hoof" : "Upper leg");
        }

        // Axle at the origin. Shafts run between the bed and brass collar fittings.
        internal Mesh TrailCart(bool damaged=false)
        {
            Log(Vector3.left*.48f,Vector3.right*.48f,.048f,Iron,Gold);
            for(int i=-3;i<=3;i++)
                Block(0,.087f,i*.119f,.73f,.052f,.114f,Weather(Heart));
            for(int side=-1;side<=1;side+=2)
            {
                for(int row=0;row<3;row++)
                {
                    Block(.345f*side,.154f+row*.079f,0,.044f,.072f,.823f,Weather(Pine));
                    Block(0,.154f+row*.079f,.39f*side,.65f,.072f,.04f,Weather(Heart));
                }
                for(int end=-1;end<=1;end+=2)
                {
                    Block(.371f*side,.224f,.315f*end,.038f,.347f,.059f,LeatherTrace);
                    Block(.392f*side,.325f,.315f*end,.01f,.025f,.028f,Gold);
                }
                var tip=new Vector3(.245f*side,.235f,damaged ? .52f : 1.335f);
                Beam(new Vector3(.31f*side,.046f,-.41f),tip,.047f,Bark);
                Nodule(tip,Vector3.one*.033f,damaged ? Heart : Gold);
            }
            return Join("Ash cart with draw shafts");
        }

        internal Mesh TrailWheels(bool damaged=false)
        {
            for(int side=-1;side<=1;side+=2)
            {
                bool loose=damaged && side==1;
                var hub=loose ? new Vector3(.55f,-.165f,-.22f) : Vector3.right*(.444f*side);
                var tilt=loose ? Quaternion.Euler(0,0,72) : Quaternion.identity;
                Vector3 Rim(int i,float r)=>hub+tilt*new Vector3(0,Cos(i*PI/10),Sin(i*PI/10))*r;
                for(int i=0;i<20;i++)
                {
                    Beam(Rim(i,.263f),Rim(i+1,.263f),.05f,Pine);
                    Beam(Rim(i,.29f),Rim(i+1,.29f),.022f,Iron);
                    if(i%2==0) Beam(hub,Rim(i,.25f),.031f,Heart);
                }
                var pin=tilt*Vector3.right*.057f;
                Log(hub-pin,hub+pin,.072f,LeatherTrace,Gold);
            }
            return Join("Iron-shod wheels");
        }

    }

    public sealed partial class ValleyWorld
    {
        Transform pony,cartAxle,ironWheels,partyLoad;
        readonly Transform[] horseLegs=new Transform[8], companions=new Transform[2];
        readonly ResidentRig[] guestRigs=new ResidentRig[2];
        const float PonyScale=.74f;

        void PrepareParty()
        {
            pony=Root("Dun pony",0,0);
            pony.localScale=Vector3.one*PonyScale;
            Shadow(pony,.38f);
            Draw("Horse",Keep(new BuildingModel().TrailPony()),solidSurface,pony);
            var upper=Keep(new BuildingModel().TrailLeg(false));
            var lower=Keep(new BuildingModel().TrailLeg(true));
            for(int i=0;i<8;i++)
                horseLegs[i]=Draw("Leg",i%2==0?upper:lower,solidSurface,pony).transform;
            cartAxle=Draw("Cart",Keep(new BuildingModel().TrailCart()),solidSurface,pony).transform;
            ironWheels=Draw("Wheels",Keep(new BuildingModel().TrailWheels()),solidSurface,cartAxle).transform;
            partyLoad=new GameObject("Two sacks").transform;
            partyLoad.SetParent(cartAxle,false);
            var sack=Keep(new BuildingModel().GrainBag());
            for(int i=0;i<2;i++)
            {
                var grain=Draw("Grain",sack,solidSurface,partyLoad).transform;
                grain.localScale=Vector3.one*1.35f;
                grain.localPosition=new Vector3(i*.308f-.154f,.119f,0);
                string guest=i==0 ? "Marta" : "Erik";
                var root=companions[i]=Root(guest,0,0);
                Shadow(root,.22f);
                guestRigs[i]=DrawWalker(i*2,guest,root,out _);
            }
        }

        void ShowInvitedParty()
        {
            if(!town.InvitationSent) return;
            if(!pony) PrepareParty();
            float left=town.RemainingApproach;
            float forward=town.ApproachCells>0 ? -1 : 1;
            float x=town.StopX+left,z=town.StopZ-1.11f;
            float distance=Abs(town.ApproachCells)-Abs(left);
            pony.position=Ground(x+forward*.42f,z);
            pony.rotation=Quaternion.Euler(0,forward*90,0);
            var axle=Ground(x+forward*(.42f-1.24f*PonyScale),z);
            cartAxle.localPosition=new Vector3(0,.3f+(axle.y-pony.position.y)/PonyScale,-1.24f);
            ironWheels.localRotation=Quaternion.Euler(distance*Rad2Deg/(PonyScale*.3f),0,0);
            partyLoad.gameObject.SetActive(!town.PartyArrived);
            float motion=Clamp01(Abs(left)*4);
            for(int leg=0;leg<4;leg++)
            {
                float side=leg%2==0 ? -1 : 1, hip=leg<2 ? .246f : -.255f;
                float phase=2*PI*(distance/(.98f*PonyScale)+.25f*leg+.25f*(leg%2));
                float swing=Sin(phase)*motion;
                var top=new Vector3(side*.116f,.64f,hip);
                float stride=.15f*swing;
                float floor=(Height(pony.position.x+forward*(hip+stride)*PonyScale,z)-pony.position.y)/PonyScale;
                var foot=new Vector3(top.x,.046f+floor+.10f*Max(0,Cos(phase))*motion,hip+stride);
                var knee=(top+foot)*.5f+Vector3.forward*((leg<2?.04f:-.082f)-.058f*swing);
                Segment(horseLegs[leg*2],top,knee);
                Segment(horseLegs[leg*2+1],knee,foot);
            }
            for(int i=0;i<2;i++)
            {
                // Step alongside the load, then alternate tending the fire and harness.
                float side=i==0 ? -1 : 1;
                float chore=town.PartyArrived ? .5f+.5f*Sin(clock*1.2f+i*PI) : 0;
                float offset=chore*(i==0 ? .38f : 1.53f);
                var actor=companions[i];
                actor.position=Ground(x+side*1.237f,z+offset);
                var heading=Vector3.Lerp(Vector3.right*forward,new Vector3(-side,0,-.22f),1-motion);
                actor.rotation=Quaternion.LookRotation(heading);
                float reach=town.UnloadingCart ? .5f+.5f*Sin(clock*3+i*PI) : chore;
                float walking=town.PartyArrived ? Abs(Cos(clock*1.2f))*.68f : motion;
                guestRigs[i].Pose(Repeat((distance+offset)/1.44f,1),walking,Good.None,0,reach);
            }
        }

        static void Segment(Transform part,Vector3 start,Vector3 end)
        {
            part.localPosition=start;
            part.localRotation=Quaternion.FromToRotation(Vector3.down,end-start);
            part.localScale=new Vector3(1,(end-start).magnitude,1);
        }
    }
}
