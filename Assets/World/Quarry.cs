using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal const float PitX=-.32f, PitZ=.5f, Pulley=1.94f;
        internal static readonly Vector3 DrumCentre=new(1.09f,.89f,PitZ), CrankGrip=new(0,.14f,-.41f);
        static readonly Color Oak=Dye(0xc38345), Rope=Dye(0xd6ac6c);
        static readonly Color Amber=new Color(1,.58f,.12f,.2f);

        // A chipped octagonal stone with a bevel catching light along its upper edge.
        void SplitStone(float x,float y,float z,float w,float h,float d,Color tint)
        {
            float a=w*.5f,b=d*.5f,c=Min(a,b)*(.24f+.19f*Roll());
            var p=new Vector3(x,y,z);
            var rim=new[]{new Vector3(-a+c,0,-b),new Vector3(-a,0,-b+c),new Vector3(-a,0,b-c),
                new Vector3(-a+c,0,b),new Vector3(a-c,0,b),new Vector3(a,0,b-c),
                new Vector3(a,0,-b+c),new Vector3(a-c,0,-b)};
            void Face(Vector3 u,Vector3 v,Vector3 r,Color colour)
            {
                int k=vertices.Count;
                vertices.Add(p+u); vertices.Add(p+v); vertices.Add(p+r);
                for(int i=0;i<3;i++) { triangles.Add(k+i); colours.Add(colour); }
            }
            var drop=Vector3.down*h;
            var bevel=Vector3.down*Min(h*.3f,.04f);
            for(int i=0;i<8;i++)
            {
                var u=rim[i]; var v=rim[(i+1)%8];
                var tone=Weather(tint);
                Face(Vector3.zero,u*.87f,v*.87f,tint);
                Face(u*.87f,u+bevel,v+bevel,tone);
                Face(u*.87f,v+bevel,v*.87f,tone);
                Face(u+bevel,u+drop,v+drop,tone);
                Face(u+bevel,v+drop,v+bevel,tone);
            }
        }

        // Start under the skip, then open a connected spiral to the outer corners.
        static readonly int[] CutOrder={8,1,2,7,0,3,6,5,4};
        internal static Vector3 CutOffset(int cuts)
        {
            if(cuts>=Site.QuarryLimit) return Vector3.zero;
            int i=System.Array.IndexOf(CutOrder,cuts%Site.QuarrySections);
            // Stay inside the lining, clear of the ladder and wall lamps.
            return new Vector3(i%3-1,0,i/3-1)*.44f;
        }

        internal Mesh QuarryBed(int cuts)
        {
            for(int i=0;i<9;i++)
            {
                int level=(cuts+8-CutOrder[i])/Site.QuarrySections;
                float x=PitX+(i%3-1)*.6f,z=PitZ+(i/3-1)*.6f;
                float top=-.075f-.37f*level;
                var tint=level switch {0=>Dye(0xd3c2a4),1=>Dye(0x716966),2=>Dye(0x393d43),_=>Dye(0x141d2a)};
                Block(x,top-.25f,z,.601f,.42f,.601f,tint);
                SplitStone(x,top,z,.596f,.46f,.596f,Weather(tint));
                for(int j=0;j<4;j++)
                    SplitStone(x+.39f*(Roll()-.5f),top+.015f+.03f*Roll(),z+.4f*(Roll()-.5f),.055f+.09f*Roll(),.06f,.075f,tint);
            }
            return Join("Quarry floor "+cuts);
        }

        internal static readonly Vector3 JibPivot=new(.79f,1.87f,PitZ);
        internal static readonly Vector3 JibTip=new(PitX-JibPivot.x,Pulley-JibPivot.y,0);

        internal Mesh QuarryJib()
        {
            for(int side=-1;side<=1;side+=2)
            {
                Beam(new Vector3(.94f,1.87f,PitZ+side*.096f),
                    new Vector3(-.46f,1.98f,PitZ+side*.073f),.111f,Oak);
                Beam(new Vector3(.79f,2.185f,PitZ+side*.065f),
                    new Vector3(-.28f,2.01f,PitZ+side*.07f),.047f,Heart);
            }
            Post(.79f,2.036f,PitZ,.136f,.368f,.138f,Bark);
            Block(.79f,2.18f,PitZ,.158f,.065f,.165f,Iron);
            Log(new Vector3(PitX,Pulley,PitZ-.116f),new Vector3(PitX,Pulley,PitZ+.116f),.103f,Iron,Iron);
            Beam(new Vector3(.79f,2.035f,PitZ),new Vector3(PitX,2.035f,PitZ),.028f,Rope);
            for(int i=0;i<vertices.Count;i++) vertices[i]-=JibPivot;
            return Join("Quarry jib");
        }

        internal Mesh QuarryWorks(int stage)
        {
            // Reserve the entire walking row in front of the lip.
            for(int i=0;i<8;i++)
                Block(1,.094f,-.35f+.24f*i,.91f,.16f,.234f,Weather(Oak));
            for(int side=-1;side<=1;side+=2)
            {
                float z=PitZ+side*.88f;
                for(int k=0;k<4;k++)
                {
                    float x=PitX-.87f+k*.56f;
                    if(side<0 && k>1) continue;
                    Block(x,.155f,z,.059f,.37f,.058f,Bark);
                    if(k>0) Beam(new Vector3(x-.56f,.27f,z),new Vector3(x,.253f,z),.046f,Oak);
                }
                Block(PitX-.87f,.227f,PitZ+side*.44f,.05f,.05f,.91f,Oak);
            }
            Block(PitX-.87f,.158f,PitZ,.064f,.365f,.064f,Bark);
            if(stage>=2)
            {
                for(int side=-1;side<=1;side+=2)
                {
                    float z=PitZ+side*.259f;
                    Post(.79f,.97f,z,.133f,1.63f,.136f,Weather(Oak));
                    Beam(new Vector3(1.37f,.21f,z),new Vector3(.79f,1.69f,z),.103f,Bark);
                    Beam(new Vector3(.79f,1.33f,z),new Vector3(.53f,1.74f,z),.075f,Heart);
                    foreach(float y in new[]{.31f,.96f,1.72f})
                    {
                        Block(.79f,y,z,.157f,.069f,.154f,Iron);
                        Block(.79f,y,z+side*.082f,.038f,.04f,.019f,Heart);
                    }
                }
                Block(.79f,1.737f,PitZ,.61f,.104f,.663f,Bark);
                Log(new Vector3(.79f,1.78f,PitZ),JibPivot,.157f,Iron,Iron);
            }
            if(stage>=3)
            {
                for(int side=-1;side<=1;side+=2)
                    Post(1.09f,.535f,PitZ+side*.211f,.108f,.77f,.096f,Bark);
                Beam(new Vector3(1.19f,.94f,PitZ),new Vector3(.79f,2.035f,PitZ),.028f,Rope);
                Block(1.14f,1.55f,.76f,.026f,.24f,.024f,Iron);
                Block(1.14f,1.41f,.76f,.103f,.129f,.103f,Amber);
                Block(1.14f,1.49f,.76f,.14f,.041f,.14f,Iron);
                Block(1.14f,1.34f,.76f,.126f,.029f,.126f,Iron);
                for(int i=-1;i<=1;i+=2)
                for(int j=-1;j<=1;j+=2)
                    Block(1.14f+.05f*i,1.41f,.76f+.05f*j,.014f,.132f,.014f,Iron);
            }
            return Join("Quarry stage "+stage);
        }

        internal Mesh QuarryLining()
        {
            for(int side=-1;side<=1;side+=2)
            for(int row=0;row<4;row++)
            {
                float y=.025f-.335f*row;
                var stone=Color.Lerp(Dye(0xb9aa91),Dye(0x283041),row/3f);
                for(int i=0;i<6;i++)
                {
                    float a=(i-2.5f)*.31f;
                    float edge=side*(.885f+.062f*Roll());
                    SplitStone(PitX+a,y,PitZ+edge,.328f,.36f,.233f,Weather(stone));
                    SplitStone(PitX+edge,y,PitZ+a,.227f,.36f,.326f,Weather(stone));
                }
            }
            for(int side=-1;side<=1;side+=2)
                Block(PitX+side*.13f,-.54f,1.237f,.035f,1.27f,.043f,Oak);
            for(int j=0;j<7;j++) Block(PitX,-.12f-j*.16f,1.21f,.28f,.032f,.037f,Heart);
            for(int j=0;j<2;j++)
            {
                Block(.407f,-.24f-j*.47f,.87f,.091f,.107f,.091f,Amber);
                Block(.407f,-.17f-j*.47f,.87f,.12f,.034f,.112f,Iron);
            }
            return Join("Split granite");
        }

        internal Mesh QuarrySkip(Good load)
        {
            Block(0,.026f,0,.427f,.051f,.394f,Bark);
            for(int side=-1;side<=1;side+=2)
            {
                for(int i=0;i<3;i++)
                {
                    Block(0,.075f+i*.069f,.181f*side,.415f,.063f,.037f,Weather(Oak));
                    Block(.189f*side,.075f+i*.069f,0,.037f,.063f,.332f,Weather(Oak));
                }
                for(int end=-1;end<=1;end+=2)
                {
                    Block(side*.146f,.128f,end*.2f,.039f,.257f,.027f,Iron);
                    Beam(new Vector3(side*.146f,.25f,end*.19f),Vector3.up*.558f,.022f,Rope);
                    if(load!=Good.None)
                        SplitStone(side*.068f,.31f+Roll()*.066f,end*.068f,.154f,.176f,.145f,
                            Weather(load==Good.Copper ? Dye(0xb7673f) : Stone));
                }
            }
            return Join("Skip "+load);
        }

        internal Mesh QuarryDrum()
        {
            void Reel(float z,float length,float radius,Color colour) =>
                Log(new Vector3(0,0,z),new Vector3(0,0,z+length),radius,colour,Iron);
            Reel(-.32f,.64f,.122f,Bark);
            for(int i=-5;i<=5;i++) Reel(i*.033f,.031f,.14f,Rope);
            for(int side=-1;side<=1;side+=2) Reel(side*.211f,.043f,.192f,Oak);
            Block(0,CrankGrip.y*.5f,-.335f,.045f,CrankGrip.y+.04f,.045f,Iron);
            Block(0,CrankGrip.y,CrankGrip.z,.048f,.05f,.17f,Heart);
            return Join("Winding drum");
        }

        internal Mesh QuarryLine()
        {
            Block(0,-.5f,0,.029f,1,.029f,Rope);
            return Join("Hemp line");
        }
    }

    public sealed partial class ValleyWorld
    {
        readonly Mesh[] quarryBeds=new Mesh[Site.QuarryLimit+1];
        Mesh quarryJib,quarryLining,quarrySkip,stoneSkip,copperSkip,quarryLine,quarryDrum;
        sealed class QuarryLift
        {
            public int index,duration,remaining;
            public Worker operatorAtDrum;
            public MeshFilter bed,skip;
            public Transform line,drum,jib;
            public float swing,step,reach,phase;
        }
        readonly List<QuarryLift> lifts=new();
        readonly List<int> quarryCells=new();

        void SyncQuarries()
        {
            // Ordinary building stages must not force another map texture upload.
            int matched=0;
            for(int i=0;i<town.Sites.Count;i++)
            {
                var s=town.Sites[i];
                if(s.Kind!=Kind.Quarry || !s.Complete || town.SoloJourney) continue;
                if(matched>=lifts.Count || lifts[matched].index!=i ||
                    lifts[matched].bed.transform.parent!=houses[i]) { matched=-1; break; }
                matched++;
            }
            if(matched==lifts.Count) return;
            foreach(int k in quarryCells) { mask[k].r=0; mask[k].b=0; }
            quarryCells.Clear();
            lifts.Clear();
            for(int i=0;i<town.Sites.Count;i++)
            {
                var s=town.Sites[i];
                if(s.Kind!=Kind.Quarry || !s.Complete || town.SoloJourney) continue;
                if(!quarryLining)
                {
                    quarryLining=Keep(new BuildingModel().QuarryLining());
                    quarrySkip=Keep(new BuildingModel().QuarrySkip(Good.None));
                    stoneSkip=Keep(new BuildingModel().QuarrySkip(Good.Stone));
                    copperSkip=Keep(new BuildingModel().QuarrySkip(Good.Copper));
                    quarryDrum=Keep(new BuildingModel().QuarryDrum());
                    quarryLine=Keep(new BuildingModel().QuarryLine());
                }
                var root=houses[i];
                if(!root.Find("Pit floor"))
                {
                    Draw("Pit walls",quarryLining,solidSurface,root);
                    Draw("Pit floor",null,solidSurface,root);
                    Draw("Skip",quarrySkip,solidSurface,root);
                    Draw("Line",quarryLine,solidSurface,root);
                    Draw("Drum",quarryDrum,solidSurface,root).transform.localPosition=
                        BuildingModel.DrumCentre;
                }
                lifts.Add(new QuarryLift {
                    index=i, bed=root.Find("Pit floor").GetComponent<MeshFilter>(),
                    skip=root.Find("Skip").GetComponent<MeshFilter>(),
                    line=root.Find("Line"), drum=root.Find("Drum"), jib=root.Find("Jib")
                });
                // Encode the centre relative to each covered cell, in map coordinates.
                var offset=FacingRotation(s.Facing)*new Vector3(BuildingModel.PitX,0,BuildingModel.PitZ);
                for(int z=-1;z<=1;z++)
                for(int x=-1;x<=1;x++)
                {
                    int k=s.X+x+MapSide/2+(s.Z+z+MapSide/2)*MapSide;
                    mask[k].r=(byte)RoundToInt(128+50*(x-offset.x));
                    mask[k].b=(byte)RoundToInt(128+50*(z+offset.z));
                    quarryCells.Add(k);
                }
            }
            paths.SetPixels32(mask);
            paths.Apply();
        }

#if VALLEY_PROOF
        public float CheckSkip(int index,bool loaded,int visibleCuts,int completedCuts)
        {
            var lift=lifts.Find(l=>l.index==index);
            if(lift==null || lift.skip.sharedMesh!=(loaded ? stoneSkip : quarrySkip))
                throw new System.Exception("Unexpected quarry load");
            if(!quarryBeds[visibleCuts] || lift.bed.sharedMesh!=quarryBeds[visibleCuts] ||
                town.Sites[index].QuarryCuts!=completedCuts)
                throw new System.Exception("Quarry floor and load out of sync");
            return lift.skip.transform.localPosition.y;
        }

        public void CheckQuarryPickup(int index)
        {
            var lift=lifts.Find(l=>l.index==index);
            var operatorBody=walkers.Find(a=>a.Resident==lift.operatorAtDrum);
            var skip=lift.skip.transform;
            if(skip.localPosition.z>-.45f || lift.skip.sharedMesh!=stoneSkip ||
                Vector3.Distance(lift.jib.TransformPoint(BuildingModel.JibTip),lift.line.position)>.01f)
                throw new System.Exception("Bring the loaded skip to the gate");
            for(int side=0;side<2;side++)
            {
                var palm=operatorBody.Body.transform.TransformPoint(operatorBody.Model.Palm(side));
                var point=skip.InverseTransformPoint(palm);
                if(Abs(point.x)>.16f || Abs(point.z)>.15f || Abs(point.y-.325f)>.07f)
                    throw new System.Exception("Quarry hand outside load "+point);
            }
        }

        public void CheckQuarryReturn(int index)
        {
            var lift=lifts.Find(l=>l.index==index);
            if(lift.skip.sharedMesh!=quarrySkip || lift.swing!=0 ||
                Abs(lift.skip.transform.localPosition.x-BuildingModel.PitX)>.01f)
                throw new System.Exception("Return the empty basket");
        }

        public void CheckExcavation(int cuts)
        {
            if(cuts<0)
            {
                if(lifts.Count!=0 || quarryCells.Count!=0 || mask[MapSide/2-9+(MapSide/2-9)*MapSide].r!=0)
                    throw new System.Exception("Quarry opening survived removal");
                return;
            }
            if(lifts.Count!=1 || quarryCells.Count!=9 || !quarryBeds[cuts] ||
                lifts[0].bed.sharedMesh!=quarryBeds[cuts])
                throw new System.Exception("Missing excavation at cut "+cuts);
            var centre=Ground(-9,-9)+new Vector3(BuildingModel.PitX,0,BuildingModel.PitZ);
            if(BuildingAt(View.WorldToScreenPoint(centre)).place!=MapPlace.Site)
                throw new System.Exception("Quarry picking");
        }
#endif

        void RunQuarries(float delta,bool reduced)
        {
            foreach(var lift in lifts)
            {
                var s=town.Sites[lift.index];
                int cuts=s.QuarryCuts;
                var offset=Vector3.zero;
                const float landing=.78f;
                float height=landing;
                var basket=quarrySkip;
                Worker crew=null;
                if(!s.Suspended)
                    foreach(var worker in town.Workers)
                        if(worker.SiteIndex==lift.index && worker.Task==Work.Processing)
                        {
                            crew=worker;
                            break;
                        }
                // A meal or housing benefit can change during work. Keep the
                // duration fixed just as the simulation does at the start.
                if(crew!=null && (crew!=lift.operatorAtDrum || crew.Timer>lift.remaining))
                    lift.duration=Max(crew.Timer,town.QuarryBatchTicks(crew));
                // On an interruption park the empty jib. A completed load
                // leaves the operator's hands free of the returning basket.
                if(reduced || s.Suspended || (crew==null && lift.operatorAtDrum!=null &&
                    lift.operatorAtDrum.Cargo==Good.None)) lift.swing=0;
                else if(crew==null) lift.swing=MoveTowards(lift.swing,0,delta*1.35f);
                lift.step=lift.reach=0;
                const float contact=.44f;
                float phase=crew==null ? 0 : 1-Clamp01((crew.Timer-(float)town.Fraction)/lift.duration);
                if(crew!=null && crew==lift.operatorAtDrum && lift.phase<contact && phase>=contact)
                    TradeContact(TradeSound.Skip,new Vector2(s.X,s.Z),s);
                lift.phase=phase;
                lift.operatorAtDrum=crew;
                lift.remaining=crew?.Timer ?? 0;
                if(!reduced && crew!=null)
                {
                    bool stone=crew.Product==Good.Stone;
                    // Uncut stone is one level higher than the centre after the first cut.
                    int level=(stone ? cuts : cuts+Site.QuarrySections-1)/Site.QuarrySections;
                    float floor=-.035f-.37f*level;
                    float down=SmoothStep(0,1,InverseLerp(.12f,contact,phase));
                    float up=SmoothStep(0,1,InverseLerp(.51f,.74f,phase));
                    lift.swing=InverseLerp(.74f,.95f,phase);
                    lift.step=SmoothStep(0,1,InverseLerp(.74f,.865f,phase));
                    lift.reach=SmoothStep(0,1,InverseLerp(.90f,.975f,phase));
                    height=Lerp(landing,floor,down-up);
                    if(stone) offset=BuildingModel.CutOffset(cuts)*(down-up);
                    if(phase>=contact)
                    {
                        basket=stone ? stoneSkip : copperSkip;
                        // Show the cut at pickup. Only the simulation commits it at collection.
                        if(stone && cuts<Site.QuarryLimit) cuts++;
                    }
                }
                if(!quarryBeds[cuts]) quarryBeds[cuts]=Keep(new BuildingModel().QuarryBed(cuts));
                if(lift.bed.sharedMesh!=quarryBeds[cuts]) lift.bed.sharedMesh=quarryBeds[cuts];
                if(lift.skip.sharedMesh!=basket) lift.skip.sharedMesh=basket;
                // Keep the skip upright, with the line directly under the turning pulley.
                var turn=Quaternion.Euler(0,-74*SmoothStep(0,1,Min(1,lift.swing*1.2f)),0);
                lift.jib.localRotation=turn;
                var pulley=BuildingModel.JibPivot+turn*BuildingModel.JibTip;
                height=Lerp(height,.31f,SmoothStep(0,1,InverseLerp(.77f,1,lift.swing)));
                lift.skip.transform.localPosition=new Vector3(pulley.x,height,pulley.z)+offset;
                var rope=lift.skip.transform.localPosition+Vector3.up*.558f-pulley;
                float length=rope.magnitude;
                lift.drum.localRotation=Quaternion.Euler(0,0,(pulley.y-landing-.558f-length)/.14f*Rad2Deg);
                lift.line.localPosition=pulley;
                lift.line.localRotation=Quaternion.FromToRotation(Vector3.down,rope);
                lift.line.localScale=new Vector3(1,length,1);
            }
        }
    }
}
