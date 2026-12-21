using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        Transform cavern,caveHero,caveSpear,troll,trollClub,trollHand,caveTreasure,caveOre;
        Camera caveCamera;
        Material caveStone;
        ResidentRig caveRig;
        Mesh sealedChest;
        readonly Transform[] chambers=new Transform[TrollCave.Spring+1];
        int chamber=-1;
        float caveStride,caveTime,trollStride;

        void BuildCave(Worker worker)
        {
            cavern=new GameObject("Beneath the ruins").transform;
            cavern.SetParent(transform,false);
            cavern.position=Vector3.up*600;
            caveCamera=new GameObject("Cave camera").AddComponent<Camera>();
            caveCamera.transform.SetParent(cavern,false);
            caveCamera.clearFlags=CameraClearFlags.SolidColor;
            caveCamera.backgroundColor=new Color(.025f,.042f,.068f);
            caveCamera.orthographic=true;
            caveCamera.farClipPlane=32;
            caveCamera.transform.rotation=Quaternion.LookRotation(new Vector3(-1,-1,-1));
            caveCamera.transform.localPosition=Vector3.up*.27f-caveCamera.transform.forward*15;
            caveStone=Keep(new Material(Resources.Load<Shader>("Cave")));
            var cloth=Keep(new Material(Resources.Load<Shader>("Resident")));
            Transform Actor(string label,Mesh mesh,Transform parent) =>
                Draw(label,Keep(mesh),cloth,parent).transform;
            caveRig=new ResidentRig(worker.Face,worker.Name);
            caveHero=Actor("Runa",caveRig.Skin,cavern);
            caveHero.localScale=Vector3.one*1.23f;
            caveSpear=Actor("Wooden spear",new BuildingModel().AshSpear(),caveHero);
            troll=Actor("Moss troll",new BuildingModel().TrollTorso(),cavern);
            trollClub=Actor("Club",new BuildingModel().TrollArm(true),troll);
            trollClub.localPosition=new Vector3(.595f,1.32f,0);
            trollHand=Actor("Fist",new BuildingModel().TrollArm(false),troll);
            trollHand.localPosition=new Vector3(-.595f,1.32f,0);
            caveOre=Actor("Ore",new BuildingModel().CaveOre(),cavern);
            caveTreasure=Actor("Vault",new BuildingModel().PersonalChest(),cavern);
            caveTreasure.localRotation=Quaternion.Euler(0,180,0);
            caveTreasure.localScale=Vector3.one*1.43f;
            sealedChest=caveTreasure.GetComponent<MeshFilter>().sharedMesh;
        }

        public void ShowCave(Worker worker)
        {
            if(!cavern) BuildCave(worker);
            View.enabled=false;
            cavern.gameObject.SetActive(true);
            chamber=-1;
            caveTime=caveStride=trollStride=0;
        }

        public void HideCave()
        {
            if(cavern) cavern.gameObject.SetActive(false);
            View.enabled=true;
        }

        public Vector2 CavePixel(float x,float z) =>
            caveCamera.WorldToScreenPoint(cavern.position+new Vector3(x,0,z));

        public Vector2 CaveGround(Vector2 screenPixel)
        {
            var ray=caveCamera.ScreenPointToRay(screenPixel);
            var point=ray.GetPoint((cavern.position.y-ray.origin.y)/ray.direction.y)-cavern.position;
            return new Vector2(point.x,point.z);
        }

        public void CaveFrame(TrollCave c,float dt,bool reduced)
        {
            caveCamera.orthographicSize=c.Wide ? Max(6.83f,5.63f/caveCamera.aspect) : Max(5.86f,4.72f/caveCamera.aspect);
            bool arrived=chamber!=c.Room;
            if(arrived)
            {
                chamber=c.Room;
                if(!chambers[chamber])
                    chambers[chamber]=Draw("Chamber",Keep(new BuildingModel().CaveHall(c)),caveStone,cavern).transform;
                for(int i=0;i<chambers.Length;i++)
                    if(chambers[i]) chambers[i].gameObject.SetActive(i==chamber);
                caveTreasure.gameObject.SetActive(chamber==TrollCave.Vault);
                caveTreasure.localPosition=new Vector3(0,.066f,c.DoorZ);
                caveStone.SetFloat("_Limit",c.Limit);
                caveStone.SetFloat("_Fork",chamber==TrollCave.Fork ? 1 : 0);
                caveStone.SetFloat("_Spring",chamber==TrollCave.Spring ? 1 : 0);
                caveHero.localRotation=Quaternion.LookRotation(Vector3.back);
            }
            if(!reduced) caveTime+=dt;
            bool danger=c.TrollHealth>0;
            bool striking=c.Windup>0;
            troll.gameObject.SetActive(danger);
            caveOre.gameObject.SetActive(c.OreWaiting);
            caveOre.localPosition=new Vector3(c.TrollX,0,c.TrollZ);
            if(chamber==TrollCave.Vault) caveTreasure.GetComponent<MeshFilter>().sharedMesh=c.ChestOpen ? OpenCache : sealedChest;
            caveStone.SetFloat("_Fire",1+.035f*Sin(caveTime*8));
            caveStone.SetFloat("_Treasure",chamber==TrollCave.Vault && !danger && !c.ChestOpen ? 1 : 0);
            caveStone.SetVector("_Runa",new Vector4(c.X,c.Z,c.Guard>0 ? 1 : 0));
            caveStone.SetVector("_Enemy",danger || c.OreWaiting ?
                new Vector4(c.TrollX,c.TrollZ,striking ? 1 : 0) : new Vector4(25,25,0));

            var hero=new Vector3(c.X,0,c.Z);
            var foe=new Vector3(c.TrollX,0,c.TrollZ);
            var motion=arrived ? Vector3.zero : hero-caveHero.localPosition;
            var facing=danger && (motion.sqrMagnitude<.0001f || c.Thrust>0 || c.Guard>0) ? foe-hero : motion;
            if(facing.sqrMagnitude>.0001f) caveHero.localRotation=Quaternion.LookRotation(facing);
            caveHero.localPosition=hero;
            caveStride+=motion.magnitude*.82f;
            float thrust=reduced ? 0 : Sin(c.Thrust*PI/9);
            caveRig.Pose(caveStride,!reduced && motion.sqrMagnitude>.0001f ? 1 : 0,Good.None,thrust,0,.4f+.6f*thrust);
            caveSpear.localPosition=caveRig.ToolGrip;
            caveSpear.localRotation=c.Guard>0 ? Quaternion.Euler(-28,-83,0) :
                Quaternion.Euler(Lerp(-25,-3,thrust),-5,0);
            if(!danger) return;

            var step=arrived ? 0 : Vector3.Distance(troll.localPosition,foe);
            trollStride+=step*6;
            float sway=reduced || step<.0001f ? 0 : Sin(trollStride);
            float slam=!reduced && c.Recovery>22 ? (c.Recovery-22)*.1f : 0;
            troll.localPosition=foe;
            if((hero-foe).sqrMagnitude>.0001f)
                troll.localRotation=Quaternion.LookRotation(hero-foe)*Quaternion.Euler(slam*13,0,sway*5);
            trollClub.localRotation=Quaternion.Euler(striking ? -118 : -16-sway*20+slam*32,0,9);
            trollHand.localRotation=Quaternion.Euler(striking ? -47 : -23+sway*18,0,-12);
        }
    }
}
