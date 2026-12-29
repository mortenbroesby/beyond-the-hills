using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh Garland()
        {
            Vector3 Knot(float t)=>new Vector3(3.9f*t,1.98f-.25f*Sin(t*PI),0);
            for(int i=0;i<24;i++) Beam(Knot(i/24f),Knot((i+1)/24f),.016f,Heart);
            for(int i=0;i<=1;i++)
            {
                var point=Knot(i);
                Beam(point,point+Vector3.down*2,.063f,Pine);
                Nodule(point,Vector3.one*.074f,Ochre);
            }
            return Join("The lantern line");
        }

        internal Mesh SilkLamp(int color,bool lit)
        {
            var hue=color switch { 0=>new Color(1,.33f,.15f,.2f),1=>new Color(1,.79f,.25f,.2f),_=>new Color(.23f,.84f,.89f,.2f) };
            if(!lit) hue=Color.Lerp(Bark,hue,.28f);
            Beam(Vector3.zero,Vector3.down*.14f,.014f,Heart);
            Nodule(Vector3.down*.24f,new Vector3(.112f,.133f,.112f),hue);
            for(int end=-1;end<=1;end+=2)
                Block(0,-.24f+.115f*end,0,.123f,.033f,.123f,Ochre);
            Beam(Vector3.down*.36f,Vector3.down*.45f,.019f,Red);
            return Join("Silk and brass");
        }
    }

    public sealed partial class ValleyWorld
    {
        Transform festival;
        readonly Transform[] guestsAtGate=new Transform[2];
        readonly ResidentRig[] lanternGuests=new ResidentRig[2];
        readonly GameObject[,] silk=new GameObject[9,2];

        public void Courtyard(int guests,int lights,float arrival,bool quiet)
        {
            if(!lanternInn) return;
            if(!festival)
            {
                festival=Draw("Lantern Night",Keep(new BuildingModel().Garland()),solidSurface,lanternInn).transform;
                festival.localPosition=new Vector3(-1.95f,0,-1.96f);
                var paper=new Mesh[3,2];
                for(int i=0;i<9;i++)
                {
                    float t=(i+1)*.1f;
                    for(int j=0;j<2;j++)
                    {
                        var mesh=paper[i%3,j]??=Keep(new BuildingModel().SilkLamp(i%3,j==1));
                        var lamp=Draw("Festival light",mesh,solidSurface,festival).transform;
                        lamp.localPosition=new Vector3(3.9f*t,1.98f-.25f*Sin(t*PI),0);
                        silk[i,j]=lamp.gameObject;
                    }
                }
                for(int i=0;i<2;i++)
                {
                    var guest=guestsAtGate[i]=Root(i==0 ? "Signe" : "Nils",0,0);
                    guest.SetParent(festival,false);
                    lanternGuests[i]=DrawWalker(3+i,guest.name,guest,out _);
                    Shadow(guest,.23f);
                }
            }
            festival.gameObject.SetActive(true);
            for(int i=0;i<9;i++)
            {
                bool on=lights==7 || (i>=3 && i<=5 && (lights&(1<<(i-3)))!=0);
                silk[i,0].SetActive(!on);
                silk[i,1].SetActive(on);
            }
            for(int i=0;i<2;i++)
            {
                var guest=guestsAtGate[i];
                guest.gameObject.SetActive(i<guests);
                if(i>=guests) continue;
                float t=quiet || i<guests-1 ? 1 : Clamp01(arrival);
                float sign=i==0 ? 1 : -1;
                guest.localPosition=new Vector3(1.95f-sign*(.88f+1.6f*(1-t)),0,-.32f);
                guest.localRotation=Quaternion.LookRotation(new Vector3(sign,0,t*.84f));
                lanternGuests[i].Pose(Repeat(t*2,1),Clamp01((1-t)*7),Good.None,0,idle:(quiet ? 0 : Time.unscaledTime+i,quiet ? 0 : 1));
            }
        }

        public void LeaveCourtyard()
        {
            if(festival) festival.gameObject.SetActive(town.CourtyardLit);
        }
    }
}
