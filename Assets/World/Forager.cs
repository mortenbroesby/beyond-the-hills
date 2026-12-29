using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        void FillBasket(Vector3 centre,Crop crop)
        {
            for(int i=0;i<5;i++)
            {
                var a=centre+Vector3.up*(i*.034f-.08f);
                Log(a,a+Vector3.up*.034f,.132f+.012f*i,i%2==0 ? Pine : Heart,Bark);
            }
            for(int i=0;i<13;i++)
            {
                float a=i*2.4f, r=.036f*Sqrt(i);
                var b=centre+new Vector3(Cos(a)*r,.115f-r*.36f,Sin(a)*r);
                if(crop==Crop.Carrot)
                {
                    var shoulder=b+Vector3.up*.08f;
                    Log(b-Vector3.up*.025f,shoulder,.03f,Dye(0xd95316),Dye(0xff9229));
                    Beam(shoulder,shoulder+new Vector3(Cos(a)*.042f,.052f,Sin(a)*.042f),.021f,Dye(0x82a933));
                }
                else if(crop==Crop.Potato)
                    Log(b,b+Vector3.up*.062f,.048f,Dye(0xa56834),Dye(0xe1b473));
                else Log(b,b+Vector3.up*.052f,.041f,Red,Dye(0xe64232));
            }
            for(int i=-1;i<=1;i+=2)
                Beam(centre+new Vector3(i*.153f,.07f,0),centre+new Vector3(i*.07f,.226f,0),.022f,Bark);
            Beam(centre+new Vector3(-.07f,.226f,0),centre+new Vector3(.07f,.226f,0),.022f,Pine);
        }

        internal Mesh Basket(Crop crop=Crop.None)
        {
            FillBasket(Vector3.zero,crop);
            return Join(crop==Crop.None ? "Lingonberries" : crop+" basket");
        }

        void BerryStall()
        {
            for(int side=-1;side<=1;side+=2)
            {
                Block(.43f*side,.23f,-.04f,.074f,.46f,.28f,Bark);
                Block(0,.44f,-.04f+.083f*side,1.1f,.075f,.164f,Weather(Pine));
            }
            // A short scalloped linen valance shades the berry counter.
            for(int i=-4;i<=4;i++)
            {
                var shade=i%2==0 ? Dye(0x963c37) : Trim;
                Board(new Vector3(.132f*i,1.12f,-.156f),new Vector3(.131f,.045f,.32f),
                    shade,Quaternion.Euler(-14,0,0));
                Block(.132f*i,1.04f,-.309f,.131f,.095f,.035f,shade);
            }
            Beam(new Vector3(0,1.26f,-.09f),new Vector3(0,1.54f,-.09f),.055f,Trim);
            for(int i=-1;i<=1;i++)
                Log(new Vector3(i*.103f,1.32f+Abs(i)*.08f,-.096f),
                    new Vector3(i*.103f,1.32f+Abs(i)*.08f,-.14f),.078f,Heart,Red);
        }

        internal Mesh BerryBush(int stage)
        {
            for(int i=0;i<11;i++)
            {
                float a=i*2.4f,r=.094f*Sqrt(i);
                var tip=new Vector3(Cos(a)*r,.40f-.59f*r+.11f*Roll(),Sin(a)*r);
                Beam(Vector3.zero,tip,.024f,Bark);
                for(int j=0;j<5;j++)
                    Board(tip+new Vector3(.074f*Cos(j*1.25f),-.022f*j,.074f*Sin(j*1.25f)),
                        new Vector3(.125f,.058f,.17f),Weather(j<2 ? Dye(0x84a648) : Dye(0x40733c)),
                        Quaternion.Euler(22,j*72+i*32,15));
                if(stage==0) continue;
                for(int j=0;j<3;j++)
                {
                    var p=tip+new Vector3(.065f*Cos(j*2.1f),.044f,.065f*Sin(j*2.1f));
                    Log(p,p+Vector3.up*.052f,stage==2 ? .047f : .024f,
                        stage==2 ? Red : Trim,stage==2 ? Dye(0xf34532) : Trim);
                }
            }
            return Join("Lingonberry bush");
        }
    }

    public sealed partial class ValleyWorld
    {
        readonly Mesh[] berryStages=new Mesh[3];
        readonly Dictionary<Vector2Int,MeshFilter> bushes=new();

        void BerryBeds()
        {
            occupied.Clear();
            foreach(var hut in town.Sites)
            {
                if(hut.Kind!=Kind.Forager) continue;
                foreach(var p in hut.Patches)
                {
                    var cell=new Vector2Int(p.X,p.Z);
                    occupied.Add(cell);
                    int stage=p.Ripe ? 2 : p.Age<BerryPatch.Ripen/2 ? 0 : 1;
                    if(p.Pending && !stake) stake=Keep(new BuildingModel().FieldStake());
                    if(!p.Pending && !berryStages[stage]) berryStages[stage]=Keep(new BuildingModel().BerryBush(stage));
                    var mesh=p.Pending ? stake : berryStages[stage];
                    if(!bushes.TryGetValue(cell,out var plant))
                    {
                        var root=Root("Berry patch",p.X,p.Z);
                        plant=Draw("Lingonberries",mesh,solidSurface,root).GetComponent<MeshFilter>();
                        bushes.Add(cell,plant);
                        roadChanged=true;
                    }
                    if(plant.sharedMesh!=mesh) plant.sharedMesh=mesh;
                    plant.transform.localScale=Vector3.one*(!p.Pending && stage==0 ? Lerp(.36f,.98f,p.Age*2f/BerryPatch.Ripen) : 1);
                }
            }
            if(occupied.Count==bushes.Count) return;
            removed.Clear();
            foreach(var pair in bushes)
                if(!occupied.Contains(pair.Key)) removed.Add(pair.Key);
            foreach(var cell in removed)
            {
                Destroy(bushes[cell].transform.parent.gameObject);
                bushes.Remove(cell);
                roadChanged=true;
            }
        }
    }
}
