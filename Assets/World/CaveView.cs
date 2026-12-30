using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        static readonly Color32[] GemDyes={
            new(224,241,247,255),new(194,109,249,255),new(247,62,85,255),
            new(81,225,249,255),new(33,228,147,255),new(71,122,255,255)
        };
        public static Color GemColor(int index) => GemDyes[index];

        Transform cavern,caveHero,cavePick,mineProps,mineRails,mineCover,mineShaft;
        Camera caveCamera;
        Material caveStone;
        readonly Transform[] lanterns=new Transform[7];
        ResidentRig caveRig;
        CaveTrail mineFloor;
        readonly System.Collections.Generic.List<Transform> galleries=new();
        readonly System.Collections.Generic.List<Transform> seams=new();
        AudioSource drip,trickle;
        float stillness,ringAge;

        // A loop of small overlapping droplets, with no dependency on the simulation RNG.
        AudioSource SpringWater()
        {
            const int rate=24000;
            var samples=new float[rate*5];
            var random=new System.Random(481);
            for(int j=0;j<320;j++)
            {
                int start=random.Next(samples.Length);
                float hz=random.Next(375,1870);
                float gain=.046f*(375/hz);
                for(int i=0;i<rate/6;i++)
                {
                    float t=(float)i/rate;
                    samples[(start+i)%samples.Length]+=gain*Sin(2*PI*t*hz*(1+1.7f*t))*Exp(-34*t)*Min(1,t*900);
                }
            }
            var source=cavern.gameObject.AddComponent<AudioSource>();
            source.playOnAwake=false;
            source.loop=true;
            source.clip=Keep(AudioClip.Create("Mineral spring",samples.Length,1,rate,false));
            source.clip.SetData(samples,0);
            return source;
        }

        float SpringProximity(Vector3 hero)
        {
            if(mineFloor.Level!=1 && mineFloor.Level!=4) return 0;
            var vein=mineFloor.Deposits[0];
            float distance=Vector3.Distance(hero,new Vector3(vein.x,0,vein.z+1.42f));
            return SmoothStep(0,1,InverseLerp(11,1.8f,distance));
        }

        float dripWait;
        int dripCount;

        // A short rising bubble followed by two quieter reflections.
        void MineAmbience(float dt,bool nature,float proximity,bool reduced)
        {
            if(nature && dt>0 && proximity>0)
            {
                if(!trickle) trickle=SpringWater();
                trickle.volume=.88f*proximity;
                if(!trickle.isPlaying) trickle.Play();
            }
            else if(trickle && trickle.isPlaying) trickle.Stop();
            if(!reduced) ringAge+=dt;
            dripWait-=dt;
            bool due=dripWait<=0;
            if(due)
            {
                ringAge=0;
                dripWait=Lerp(3.8f+6*PerlinNoise(.31f,++dripCount*2.7f),2.35f,proximity);
            }
            caveStone.SetFloat("_RingAge",reduced ? 4 : ringAge);
            if(!nature || dt<=0)
            {
                if(drip && drip.isPlaying) drip.Stop();
                return;
            }
            if(!due) return;
            if(!drip)
            {
                const int rate=24000;
                var samples=new float[rate];
                for(int i=0;i<rate/4;i++)
                {
                    float t=(float)i/rate;
                    float drop=Sin(2*PI*t*(683+1600*t))*Exp(-28*t)*Min(1,t*800);
                    samples[i]+=drop;
                    samples[i+3621]+=drop*.23f;
                    samples[i+7053]+=drop*.09f;
                }
                drip=cavern.gameObject.AddComponent<AudioSource>();
                drip.playOnAwake=false;
                drip.volume=.11f;
                drip.clip=Keep(AudioClip.Create("Water in the mine",samples.Length,1,rate,false));
                drip.clip.SetData(samples,0);
            }
            drip.pitch=.87f+.28f*PerlinNoise(dripCount*1.63f,.41f);
            drip.Play();

        }

        bool entering;
        float caveStride,caveTime,caveWeight;

        void BuildCave(Worker worker)
        {
            cavern=new GameObject("The old workings").transform;
            cavern.SetParent(transform,false);
            cavern.position=Vector3.up*600;
            caveCamera=new GameObject("Mine camera").AddComponent<Camera>();
            caveCamera.transform.SetParent(cavern,false);
            caveCamera.clearFlags=CameraClearFlags.SolidColor;
            caveCamera.backgroundColor=new Color(.025f,.042f,.068f);
            caveCamera.orthographic=true;
            caveCamera.farClipPlane=32;
            caveStone=Keep(new Material(Resources.Load<Shader>("Cave")));
            caveStone.SetTexture("_Rock",Resources.Load<Texture2D>("MineRock"));
            caveStone.SetTexture("_Relief",Resources.Load<Texture2D>("MineRelief"));
            var door=Draw("Mosgrim",Keep(new BuildingModel().MountainDoor()),caveStone,cavern).transform;
            door.localPosition=new Vector3(CaveTrail.DoorX,1.05f,CaveTrail.DoorZ);
            door.localRotation=Quaternion.LookRotation(new Vector3(.6f,0,.8f));
            caveStone.SetVector("_Door",door.localPosition);
            var lantern=Keep(new BuildingModel().PitLantern());
            for(int i=0;i<lanterns.Length;i++)
                lanterns[i]=Draw("Oil lantern",lantern,caveStone,cavern).transform;
            mineRails=Draw("Railway",null,caveStone,cavern).transform;
            mineProps=Draw("Workings",null,caveStone,cavern).transform;
            mineShaft=Draw("Shaft",Keep(new BuildingModel().Shaft()),caveStone,cavern).transform;
            mineCover=Draw("Cave-in",Keep(new BuildingModel().ShaftCover()),caveStone,cavern).transform;
            var cloth=Keep(ResidentRig.Cloth());
            caveRig=new ResidentRig(worker.Face,worker.Name);
            caveHero=Draw("Runa",Keep(caveRig.Skin),cloth,cavern).transform;
            caveHero.localScale=Vector3.one*1.23f;
            cavePick=Draw("Pickaxe",pickaxe,cloth,caveHero).transform;
        }

        // Reuse renderers and dispose old meshes on every descent. The same
        // floor data drives collision, shaft positions and visual geometry.
        void ShowGallery(CaveTrail floor)
        {
            mineFloor=floor;
            PlaceMineLife(floor);
            entering=true;
            caveStride=caveWeight=0;
            int part=0;
            for(int z=-CaveTrail.Radius;z<CaveTrail.Radius;z+=BuildingModel.MineChunk)
            for(int x=-CaveTrail.Radius;x<CaveTrail.Radius;x+=BuildingModel.MineChunk)
            {
                var chunk=new BuildingModel().MineRock(floor,x,z);
                if(!chunk) continue;
                if(part==galleries.Count) galleries.Add(Draw("Gallery",null,caveStone,cavern).transform);
                SetModel(galleries[part++],chunk);
            }
            for(;part<galleries.Count;part++) SetModel(galleries[part],null);
            var lights=new Vector4[lanterns.Length];
            SetModel(mineRails,new BuildingModel().Haulage(floor));
            SetModel(mineProps,new BuildingModel().MineTimbers(floor,lights));
            for(int i=0;i<lights.Length;i++) lanterns[i].localPosition=lights[i];
            caveStone.SetVectorArray("_Lamps",lights);
            caveStone.SetVector("_Entry",new Vector4(floor.UpX,floor.UpZ,floor.Level==0 ? 1 : 0));
            caveStone.SetVector("_Deep",new Vector4(floor.DownX,floor.DownZ,floor.HasDown ? 0 : 1));
            mineShaft.localPosition=mineCover.localPosition=new Vector3(floor.DownX,0,floor.DownZ);
            for(int i=0;i<floor.Deposits.Length;i++)
            {
                var d=floor.Deposits[i];
                if(i==seams.Count) seams.Add(Draw("Deposit",null,caveStone,cavern).transform);
                SetModel(seams[i],new BuildingModel().MineSeam(d.gem,d.ore));
                seams[i].localPosition=new Vector3(d.x,0,d.z);
            }
            for(int i=floor.Deposits.Length;i<seams.Count;i++) SetModel(seams[i],null);
        }

        public void ShowCave(Worker worker)
        {
            if(!cavern) BuildCave(worker);
            View.enabled=false;
            cavern.gameObject.SetActive(true);
            // The door is set into one wall. Leave the outdoor bearing on View.
            caveCamera.transform.rotation=Projection(0);
            entering=true;
            dripWait=2;
            caveTime=caveStride=caveWeight=0;
        }

        public void HideCave()
        {
            if(cavern) cavern.gameObject.SetActive(false);
            emerge=Lit(ValleyLight.Finish) ? 1 : 0;
            View.enabled=true;
        }

        public Vector2 CavePixel(float x,float z) =>
            caveCamera.WorldToScreenPoint(cavern.position+new Vector3(x,0,z));

        public void CaveFrame(GemMine c,float dt,bool reduced,bool nature=false)
        {
            if(mineFloor!=c.Floor) ShowGallery(c.Floor);

            caveCamera.orthographicSize=Max(4.35f,3.55f/caveCamera.aspect);
            if(!reduced) caveTime+=dt;
            // Keep the camera and the feet on the same interpolated sample between 20 Hz ticks.
            var hero=new Vector3(c.X,0,c.Z);
            if(!entering)
                hero=dt==0 ? caveHero.localPosition :
                    Vector3.Lerp(new Vector3(c.PreviousX,0,c.PreviousZ),hero,(float)town.Fraction);
            float proximity=SpringProximity(hero);
            MineAmbience(dt,nature,proximity,reduced);
            bool resting=mineFloor.Level==4 && proximity>.85f && c.ExtractionTicks==0 &&
                c.X==c.PreviousX && c.Z==c.PreviousZ;
            stillness=MoveTowards(stillness,resting ? 1 : 0,dt*(resting ? .33f : 1.4f));
            caveStone.SetFloat("_Stillness",reduced && mineFloor.Level==4 ? 1 : SmoothStep(0,1,stillness));
            Scurry(hero,dt,reduced);
            // Leave room under the header for the arch on arrival.
            // Portrait already fits both the rails and the doorway.
            float size=caveCamera.orthographicSize;
            float landing=Vector3.Distance(hero,new Vector3(mineFloor.UpX,0,mineFloor.UpZ-1));
            float lift=Max(0,2.4f-.8f*(size-4.35f))*SmoothStep(1,0,landing/5);
            caveCamera.transform.localPosition=hero+Vector3.up*.48f+
                caveCamera.transform.up*lift-caveCamera.transform.forward*15;
            caveStone.SetFloat("_Adaptation",!reduced && Lit(ValleyLight.Finish) ? Max(0,1-caveTime) : 0);
            caveStone.SetFloat("_Clock",caveTime);
            caveStone.SetVector("_Resident",new Vector4(hero.x,hero.y+.57f,hero.z,1));
            mineCover.gameObject.SetActive(c.Covered);
            mineShaft.gameObject.SetActive(mineFloor.HasDown && !c.Covered);
            for(int i=0;i<mineFloor.Deposits.Length;i++) seams[i].gameObject.SetActive(!c.Mined(i));

            var motion=entering ? Vector3.zero : hero-caveHero.localPosition;
            var facing=motion;
            bool mining=c.ExtractionTicks>0;
            if(mining)
            {
                var target=mineCover;
                if(c.Outcrop>=0) target=seams[c.Outcrop];
                facing=target.localPosition-hero;
            }
            if(entering) caveHero.localRotation=Quaternion.LookRotation(Vector3.back);
            else if(facing.sqrMagnitude>.000001f) caveHero.localRotation=TurnBody(caveHero.localRotation,facing,dt);
            caveHero.localPosition=hero;
            caveStride=Repeat(caveStride+WalkCycle(motion.magnitude,dt,false),1);
            caveWeight=MoveTowards(caveWeight,motion.sqrMagnitude>.000001f ? 1 : 0,dt*10);
            float walk=reduced ? 0 : caveWeight;
            cavePick.gameObject.SetActive(mining);
            if(mining)
            {
                float strike=reduced ? .55f : .5f+.5f*Cos((c.ExtractionTicks-(float)town.Fraction)*.43f);
                caveRig.Pose(caveStride,walk,Good.None,strike,0,.4f+.6f*strike);
                cavePick.localPosition=caveRig.ToolGrip;
                cavePick.localRotation=Quaternion.Euler(82*strike-19,0,0);
            }
            else caveRig.Pose(caveStride,walk,Good.None,0);
            OutfitTraveller(caveRig,caveHero,ref caveBag);
            entering=false;
        }
    }
}
