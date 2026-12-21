using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        readonly Transform[] oreSites=new Transform[TrollCave.OreSites.Length];
        Transform cavern,caveHero,cavePick,caveSpear,caveTreasure,venom;
        Camera caveCamera;
        AudioSource caveVoice,wardenVoice,wardenImpact;
        AudioClip bellow,grunt,crash,thud;
        int previousHealth,previousRecovery;

        void WardenSounds(TrollCave.Monster boss,bool audible)
        {
            // Remember quiet frames too. Restoring or unmuting is not an attack.
            if(!audible)
            {
                wardenVoice.Stop();
                wardenImpact.Stop();
            }
            else if(!entering)
            {
                if(boss.Health!=previousHealth)
                {
                    wardenVoice.clip=previousHealth==0 ? bellow : grunt;
                    wardenVoice.Play();
                }
                if(boss.Recovery>previousRecovery)
                {
                    wardenImpact.clip=boss.Quake ? crash : thud;
                    wardenImpact.Play();
                }
            }
            previousHealth=boss.Health;
            previousRecovery=boss.Recovery;
        }

        AudioClip growl,hiss,snarl,roar;
        TrollCave.Monster calling;

        void Warn(TrollCave.Monster enemy,bool audible)
        {
            if(!audible)
            {
                caveVoice.Stop();
                calling=null;
                return;
            }
            if(!(enemy?.Windup>0)) { calling=null; return; }
            if(calling==enemy) return;
            calling=enemy;
            caveVoice.clip=enemy.Quake ? roar : enemy.Kind==TrollCave.Species.Spider ? hiss :
                enemy.Kind==TrollCave.Species.Warden ? snarl : growl;
            caveVoice.Play();
        }

        Material caveStone;
        ResidentRig caveRig;
        Mesh sealedChest;
        sealed class Sentinel
        {
            public Transform Body,Club,Hand,Ore;
            public float Stride,Flinch;
            public int Health;
            public Vector2 Velocity;
        }
        readonly Sentinel[] sentinels=new Sentinel[TrollCave.Warden+1];
        WardenRig warden;
        float wardenWalk;
        bool entering;
        float caveStride,caveTime,caveWeight;

        // Tools/giant_spider.py writes one shared mesh in Unity coordinates.
        static Mesh GiantSpider()
        {
            using var input=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("GiantSpider").bytes));
            int count=input.ReadInt32();
            var indices=new int[input.ReadInt32()];
            var points=new Vector3[count];
            var normals=new Vector3[count];
            var uv=new Vector2[count];
            Vector3 Point() => new Vector3(input.ReadSingle(),input.ReadSingle(),input.ReadSingle());
            for(int i=0;i<count;i++)
            {
                points[i]=Point();
                normals[i]=Point();
                uv[i]=new Vector2(input.ReadSingle(),input.ReadSingle());
            }
            for(int i=0;i<indices.Length;i++) indices[i]=input.ReadUInt16();
            return new Mesh { name="Giant spider",vertices=points,normals=normals,uv=uv,triangles=indices };
        }

        void BuildCave(Worker worker)
        {
            cavern=new GameObject("Beneath the ruins").transform;
            cavern.SetParent(transform,false);
            cavern.position=Vector3.up*600;
            AudioSource Voice()
            {
                var source=cavern.gameObject.AddComponent<AudioSource>();
                source.playOnAwake=false;
                source.volume=.62f;
                return source;
            }
            caveVoice=Voice();
            wardenVoice=Voice();
            wardenImpact=Voice();
            bellow=Resources.Load<AudioClip>("WardenBellow");
            grunt=Resources.Load<AudioClip>("WardenGrunt");
            crash=Resources.Load<AudioClip>("QuakeCrash");
            thud=Resources.Load<AudioClip>("ClubThud");
            growl=Resources.Load<AudioClip>("TrollGrowl");
            hiss=Resources.Load<AudioClip>("SpiderHiss");
            snarl=Resources.Load<AudioClip>("WardenSnarl");
            roar=Resources.Load<AudioClip>("VaultRoar");
            caveCamera=new GameObject("Cave camera").AddComponent<Camera>();
            caveCamera.transform.SetParent(cavern,false);
            caveCamera.clearFlags=CameraClearFlags.SolidColor;
            caveCamera.backgroundColor=new Color(.025f,.042f,.068f);
            caveCamera.orthographic=true;
            caveCamera.farClipPlane=32;
            caveStone=Keep(new Material(Resources.Load<Shader>("Cave")));
            caveStone.SetVectorArray("_Braziers",BuildingModel.Braziers);
            var cloth=Keep(new Material(Resources.Load<Shader>("Resident")));
            Transform Actor(string label,Mesh mesh,Transform parent) =>
                Draw(label,Keep(mesh),cloth,parent).transform;
            caveRig=new ResidentRig(worker.Face,worker.Name);
            caveHero=Actor("Runa",caveRig.Skin,cavern);
            caveHero.localScale=Vector3.one*1.23f;
            for(int i=0;i<oreSites.Length;i++)
            {
                var p=TrollCave.OreSites[i];
                oreSites[i]=Actor(p.ore.ToString(),new BuildingModel().OreVein(p.ore==Good.Gold),cavern);
                oreSites[i].localPosition=new Vector3(p.x,0,p.z);
            }
            cavePick=Actor("Pickaxe",new BuildingModel().WorkTool(true),caveHero);
            caveSpear=Actor("Wooden spear",new BuildingModel().AshSpear(),caveHero);
            // Bound each mesh to 16-bit indices and cull distant stretches separately.
            for(int z=-20;z<20;z+=8)
                Draw("Gallery",Keep(new BuildingModel().CaveHall(z)),caveStone,cavern);
            Draw("Landmarks",Keep(new BuildingModel().CaveLandmarks()),caveStone,cavern);
            var spider=Keep(GiantSpider());
            var shell=Keep(new Material(Resources.Load<Shader>("SpiderChitin"))
                { mainTexture=Resources.Load<Texture2D>("SpiderShell") });
            for(int i=0;i<sentinels.Length;i++)
            {
                var guard=sentinels[i]=new Sentinel();
                var kind=TrollCave.KindAt(i);
                if(kind==TrollCave.Species.Spider)
                {
                    guard.Body=Draw("Giant spider",spider,shell,cavern).transform;
                    guard.Body.localScale=new Vector3(1.38f,1.05f,1.24f);
                    continue;
                }
                if(kind==TrollCave.Species.Warden)
                {
                    warden=new WardenRig(this);
                    guard.Body=warden.Body;
                    continue;
                }
                guard.Body=Actor("Moss troll",new BuildingModel().TrollTorso(),cavern);
                guard.Club=Actor("Club",new BuildingModel().TrollArm(true),guard.Body);
                guard.Club.localPosition=new Vector3(.595f,1.32f,0);
                guard.Hand=Actor("Fist",new BuildingModel().TrollArm(false),guard.Body);
                guard.Hand.localPosition=new Vector3(-.595f,1.32f,0);
                guard.Ore=Actor("Ore",new BuildingModel().CaveOre(),cavern);
            }
            venom=Actor("Venom",new BuildingModel().Venom(),cavern);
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
            caveCamera.transform.rotation=View.transform.rotation;
            entering=true;
            caveTime=caveStride=caveWeight=wardenWalk=0;
            caveTreasure.localPosition=new Vector3(CaveTrail.ChestX,.066f,CaveTrail.ChestZ);
        }

        public void HideCave()
        {
            calling=null;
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

        public void CaveFrame(TrollCave c,float dt,bool reduced,bool nature=false)
        {
            caveCamera.orthographicSize=Max(4.6f,3.55f/caveCamera.aspect);
            if(!reduced) caveTime+=dt;
            // Keep the camera and the feet on the same interpolated sample between 20 Hz ticks.
            var hero=new Vector3(c.X,0,c.Z);
            if(!entering)
                hero=dt==0 ? caveHero.localPosition :
                    Vector3.Lerp(new Vector3(c.PreviousX,0,c.PreviousZ),hero,(float)town.Fraction);
            var focus=hero+Vector3.up*.48f;
            if(c.Trial==TrollCave.Challenge.Fighting)
            {
                // Keep the raised weapon clear of the HUD, especially in landscape.
                var boss=c.Guards[TrollCave.Warden];
                var offset=new Vector3(boss.X,0,boss.Z)-hero;
                focus+=Vector3.ClampMagnitude(offset,2.4f)*.38f;
                focus+=Vector3.up*(caveCamera.aspect>1 ? 1.42f : .45f);
            }
            caveCamera.transform.localPosition=focus-caveCamera.transform.forward*15;
            caveTreasure.GetComponent<MeshFilter>().sharedMesh=c.ChestOpen ? OpenCache : sealedChest;
            caveStone.SetFloat("_Fire",1+.035f*Sin(caveTime*8));
            caveStone.SetFloat("_Treasure",c.Cleared==2 && !c.ChestOpen && c.Trial!=TrollCave.Challenge.Fighting ? 1 : 0);
            caveStone.SetVector("_Runa",new Vector4(hero.x,hero.z,c.Guard>0 ? 1 : 0));
            var enemy=c.Enemy;
            Warn(enemy,nature && dt>0);
            WardenSounds(c.Guards[TrollCave.Warden],nature && dt>0);
            var pool=c.VenomPool;
            caveStone.SetVector("_Pool",pool==null ? Vector4.zero :
                new Vector4(pool.AimX,pool.AimZ,pool.Radius,1));
            caveStone.SetVector("_Enemy",enemy==null ? new Vector4(50,50,0) :
                new Vector4(enemy.X,enemy.Z,enemy.Windup>0 ? 1 : 0));
            caveStone.SetVector("_Impact",enemy?.Windup>0 ?
                new Vector4(enemy.AimX,enemy.AimZ,enemy.Radius,1) : Vector4.zero);
            bool flying=!reduced && enemy?.Kind==TrollCave.Species.Spider && enemy.Windup>0;
            venom.gameObject.SetActive(flying);
            if(flying)
            {
                float t=Clamp01((16-enemy.Windup+(float)town.Fraction)/16);
                var to=new Vector3(enemy.AimX,.05f,enemy.AimZ);
                var facingTarget=new Vector3(enemy.AimX-enemy.X,0,enemy.AimZ-enemy.Z);
                var from=new Vector3(enemy.X,.52f,enemy.Z)+facingTarget.normalized*.79f;
                venom.localPosition=Vector3.Lerp(from,to,t)+Vector3.up*(4*t*(1-t));
                venom.localRotation=Quaternion.LookRotation(to-from+Vector3.up*(4-8*t));
            }
            var motion=entering ? Vector3.zero : hero-caveHero.localPosition;
            var facing=enemy!=null && (motion.sqrMagnitude<.000001f || c.Thrust>0 || c.Guard>0) ?
                new Vector3(enemy.X,0,enemy.Z)-hero : motion;
            for(int i=0;i<oreSites.Length;i++) oreSites[i].gameObject.SetActive((c.MinedMask&(1<<i))==0);
            float thrust=reduced ? 0 : Sin(c.Thrust*PI/9);
            bool mining=c.ExtractionTicks>0;
            if(mining)
            {
                var p=TrollCave.OreSites[c.Outcrop];
                facing=new Vector3(p.x-c.X,0,p.z-c.Z);
                if(!reduced) thrust=.5f+.5f*Mathf.Cos(c.ExtractionTicks*.43f);
            }
            cavePick.gameObject.SetActive(mining);
            caveSpear.gameObject.SetActive(!mining);
            if(entering) caveHero.localRotation=Quaternion.LookRotation(Vector3.back);
            else if(facing.sqrMagnitude>.000001f)
                caveHero.localRotation=TurnBody(caveHero.localRotation,facing,dt);
            caveHero.localPosition=hero;
            caveStride=Repeat(caveStride+WalkCycle(motion.magnitude,dt,false),1);
            caveWeight=MoveTowards(caveWeight,motion.sqrMagnitude>.000001f ? 1 : 0,dt*10);
            caveRig.Pose(caveStride,reduced ? 0 : caveWeight,Good.None,thrust,0,.4f+.6f*thrust);
            cavePick.localPosition=caveRig.ToolGrip;
            cavePick.localRotation=Quaternion.Euler(82*thrust-19,0,0);
            caveSpear.localPosition=caveRig.ToolGrip+Vector3.forward*(thrust*.32f);
            caveSpear.localRotation=c.Guard>0 ? Quaternion.Euler(-28,-83,0) :
                Quaternion.Euler(Lerp(-25,-3,thrust),-5,0);
            for(int i=0;i<sentinels.Length;i++)
            {
                var model=sentinels[i];
                var g=c.Guards[i];
                model.Body.gameObject.SetActive(g.Health>0);
                if(model.Ore)
                {
                    model.Ore.gameObject.SetActive(g.Health==0 && !g.Taken);
                    model.Ore.localPosition=new Vector3(g.X,0,g.Z);
                }
                if(g.Health==0) continue;
                if(entering || reduced) model.Flinch=0;
                else if(g.Health<model.Health) model.Flinch=1;
                model.Health=g.Health;
                model.Flinch=MoveTowards(model.Flinch,0,dt*4);
                var prev=model.Body.localPosition;
                var target=new Vector2(g.X,g.Z);
                if(entering) model.Velocity=Vector2.zero;
                var pos=entering ? target : EaseStride(new Vector2(prev.x,prev.z),target,ref model.Velocity,dt);
                var foe=new Vector3(pos.x,0,pos.y);
                var step=entering ? 0 : Vector3.Distance(prev,foe);
                model.Stride+=step*6;
                float sway=reduced || step<.0001f ? 0 : Sin(model.Stride);
                float slam=reduced ? 0 : Clamp01(1-(g.RecoveryTicks-g.Recovery)*.125f);
                model.Body.localPosition=foe;
                var aim=g.Windup>0 ? new Vector3(g.AimX,0,g.AimZ) : hero;
                if(g.Kind==TrollCave.Species.Warden)
                {
                    // A quake targets the ground beneath the boss, not its facing direction.
                    if(g.Quake) aim=hero;
                    else if(g.Recovery>0) aim=new Vector3(g.AimX,0,g.AimZ);
                    if((aim-foe).sqrMagnitude>.0001f)
                        model.Body.localRotation=Quaternion.LookRotation(aim-foe);
                    wardenWalk=MoveTowards(wardenWalk,step>.0001f ? 1 : 0,dt*8);
                    warden.Pose(g,(float)town.Fraction,model.Stride,wardenWalk,model.Flinch,reduced);
                    continue;
                }
                if(g.Kind==TrollCave.Species.Spider)
                {
                    float rear=reduced ? 0 : g.Windup>0 ? Sin(PI*g.Windup/17) : 0;
                    model.Body.localPosition=foe+Vector3.up*(rear*.18f);
                    if((aim-foe).sqrMagnitude>.0001f)
                        model.Body.localRotation=Quaternion.LookRotation(aim-foe)*Quaternion.Euler(-rear*21+slam*12,0,0);
                    continue;
                }
                if((aim-foe).sqrMagnitude>.0001f)
                    model.Body.localRotation=Quaternion.LookRotation(aim-foe)*Quaternion.Euler(slam*13-model.Flinch*24,0,sway*5);
                model.Club.localRotation=Quaternion.Euler(g.Windup>0 ? -118 : -16-sway*20+slam*32,0,9);
                model.Hand.localRotation=Quaternion.Euler(g.Windup>0 ? -47 : g.Armoured ? -72 : -12+sway*18,0,-12);
            }
            entering=false;
        }
    }
}
