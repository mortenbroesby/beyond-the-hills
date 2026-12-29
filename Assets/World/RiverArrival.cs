using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh RiverSkiff()
        {
            // Clinker strakes follow the same narrowing stations as the floorboards.
            const int count=22;
            float Breadth(float t)=>.45f*(1-.96f*t*t);
            Vector3 Rim(float t,int side,int row)=>new Vector3(side*Breadth(t)*(.68f+.08f*row),
                .015f+row*.069f+.14f*t*t,t*1.17f);
            for(int i=0;i<count;i++)
            {
                float a=2f*i/count-1,b=2f*(i+1)/count-1,t=(a+b)*.5f;
                Block(0,.026f+.14f*t*t,t*1.17f,1.35f*Breadth(t),.056f,.108f,Weather(Heart));
                for(int s=-1;s<=1;s+=2)
                    for(int row=0;row<5;row++)
                        Beam(Rim(a,s,row),Rim(b,s,row),row==4 ? .057f : .087f,
                            row==4 ? Trim : row==3 ? Red : row%2==0 ? Bark : Heart);
            }
            for(int s=-1;s<=1;s+=2)
            {
                Block(0,.238f,s*.51f,.70f,.052f,.17f,Pine);
                Beam(new Vector3(s*.23f,.27f,-.79f),new Vector3(s*.29f,.30f,.74f),.025f,Ochre);
                Board(new Vector3(s*.238f,.28f,-.65f),new Vector3(.087f,.024f,.32f),Heart,Quaternion.identity);
            }
            return Join("Painted river skiff");
        }

        internal Mesh Courier(bool wing)
        {
            Color feather=Dye(0x51637a);
            if(wing)
            {
                for(int i=0;i<6;i++)
                    Board(new Vector3(.098f+i*.022f,0,.052f-i*.026f),new Vector3(.19f+i*.021f,.017f,.033f),
                        i==2 ? Trim : feather,Quaternion.Euler(0,14+i*2,0));
            }
            else
            {
                Nodule(Vector3.zero,new Vector3(.076f,.068f,.152f),feather);
                Nodule(new Vector3(0,.051f,.115f),Vector3.one*.058f,Bark);
                Nodule(new Vector3(0,-.027f,.065f),new Vector3(.064f,.052f,.09f),Trim);
                Block(0,.05f,.179f,.03f,.025f,.055f,Ochre);
                Block(0,0,-.165f,.099f,.02f,.148f,feather);
                Block(0,-.092f,.04f,.16f,.018f,.099f,Trim);
                Block(0,-.104f,.04f,.047f,.012f,.042f,Red);
            }
            return Join(wing ? "Flight feathers" : "Letter carrier");
        }
    }

    public sealed partial class ValleyWorld
    {
        Transform skiff,courier,portWing,starboardWing;
        public void StageRiver(float seconds,Vector2 boat,Vector2 facing,Vector3 flight,Vector3 heading)
        {
            if(!skiff)
            {
                skiff=Draw("River crossing",Keep(new BuildingModel().RiverSkiff()),solidSurface).transform;
                courier=Draw("Signe’s post",Keep(new BuildingModel().Courier(false)),solidSurface).transform;
                var wing=Keep(new BuildingModel().Courier(true));
                portWing=Draw("Left wing",wing,solidSurface,courier).transform;
                starboardWing=Draw("Right wing",wing,solidSurface,courier).transform;
            }
            bool crossing=seconds<11;
            skiff.gameObject.SetActive(crossing);
            if(crossing)
            {
                skiff.position=new Vector3(boat.x,.018f+.013f*Sin(seconds*2),-boat.y);
                skiff.rotation=Quaternion.LookRotation(new Vector3(facing.x,0,-facing.y))*Quaternion.Euler(0,0,2*Sin(2*seconds));
                var passenger=walkers[town.Player];
                passenger.Root.position=skiff.TransformPoint(0,.06f,0);
                passenger.Model.Pose(0,0,Good.None,0,idle:(seconds,1));
            }
            courier.position=flight;
            float settle=SmoothStep(0,1,InverseLerp(16.7f,17.8f,seconds));
            courier.rotation=Quaternion.Slerp(Quaternion.LookRotation(heading),
                Quaternion.LookRotation(new Vector3(-1,0,.2f)),settle);
            float flap=Lerp(Sin(seconds*21)*38,-52,settle);
            portWing.localRotation=Quaternion.Euler(0,0,180-flap);
            starboardWing.localRotation=Quaternion.Euler(0,0,flap);
        }

        public void EndRiver()
        {
            if(skiff) skiff.gameObject.SetActive(false);
            if(courier) courier.gameObject.SetActive(false);
            Refresh(0,true);
        }
    }
}
