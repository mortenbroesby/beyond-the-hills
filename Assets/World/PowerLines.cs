using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal const float PinX=.365f, PinY=2.45f;
        static readonly Color Porcelain=Dye(0xbde9e6), Verdigris=Dye(0x397e83);

        void Insulator(Vector3 tip)
        {
            void Ring(float low,float high,float radius,Color shade) =>
                Log(tip+Vector3.up*low,tip+Vector3.up*high,radius,shade,shade);
            Ring(-.22f,.04f,.035f,Iron);
            Ring(-.17f,-.04f,.059f,Verdigris);
            Ring(-.165f,-.122f,.095f,Porcelain);
            Ring(-.09f,-.05f,.08f,Porcelain);
            Ring(-.045f,.035f,.055f,Copper);
            Ring(.035f,.052f,.055f,Burnished);
        }

        internal Mesh PowerPost(bool proposed,bool warning,bool lantern)
        {
            Color timber=warning ? Red : proposed ? Gold : Pine;
            Color band=warning ? Dye(0xff673a) : proposed ? Porcelain : Copper;
            Block(0,.085f,0,.32f,.22f,.32f,Slate);
            Block(0,.205f,0,.275f,.06f,.275f,Stone);
            Log(Vector3.up*.21f,Vector3.up*2.35f,.096f,timber,Heart);
            Log(Vector3.up*.23f,Vector3.up*.62f,.107f,Tar,Iron);
            Log(Vector3.up*.56f,Vector3.up*.66f,.118f,band,band);
            Log(Vector3.up*1.78f,Vector3.up*1.87f,.11f,Iron,Iron);
            Block(0,2.2f,0,1.02f,.135f,.14f,timber);
            Block(0,2.33f,0,.202f,.07f,.2f,band);
            for(int side=-1;side<=1;side+=2)
            {
                Beam(new Vector3(0,1.85f,0),new Vector3(side*.31f,2.16f,0),.064f,Heart);
                Block(side*.47f,2.2f,0,.055f,.145f,.15f,band);
                Block(0,2.2f,side*.094f,.13f,.143f,.026f,Iron);
                Log(new Vector3(0,2.2f,side*.1f),new Vector3(0,2.2f,side*.128f),.038f,Gold,Gold);
                Insulator(new Vector3(side*PinX,PinY,0));
            }
            if(lantern) StreetLantern();
            return Join("Timber power post");
        }

        // Reuse the same scratch lists and one mesh per visible connection.
        internal void Cable(Mesh mesh,Vector3 from,Vector3 to,bool mill,bool proposed)
        {
            vertices.Clear();
            colours.Clear();
            triangles.Clear();
            if(mill)
            {
                Log(to-Vector3.up*.45f,to-Vector3.up*.17f,.083f,Iron,Copper);
                Insulator(to);
            }
            float length=Vector3.Distance(from,to);
            int steps=Clamp(CeilToInt(length*2),4,16);
            float sag=Min(.42f,length*.066f);
            var shade=proposed ? Gold : Dye(0x422924);
            var p=from;
            for(int i=1;i<=steps;i++)
            {
                float t=(float)i/steps;
                var q=Vector3.Lerp(from,to,t)-Vector3.up*(4*t*(1-t)*sag);
                Beam(p,q,proposed ? .048f : .039f,shade);
                p=q;
            }
            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetColors(colours);
            mesh.SetTriangles(triangles,0);
            mesh.RecalculateNormals();
        }
    }

    public sealed partial class ValleyWorld
    {
        readonly List<MeshRenderer> posts=new(), cables=new(), pools=new();
        readonly Mesh[] postModels=new Mesh[4];
        readonly BuildingModel wireBuilder=new();
        PoleGrid drawnGrid;
        readonly List<Pole> builtTowers=new();
        readonly List<(MeshRenderer Stand,Transform Rotor)> towers=new();
        readonly Mesh[] towerModels=new Mesh[3];
        Mesh rotorModel;
        internal int VisibleTurbines { get; private set; }
        Pole? poleChange,towerChange;
        bool poleAllowed;
        internal int VisiblePoleSpans { get; private set; }

        public Vector2 PoleScreen(int x,int z,float height) =>
            View.WorldToScreenPoint(Ground(x,z)+Vector3.up*height);

        public void ShowPoles(Pole? change,bool valid)
        {
            ClearMachinePlan();
            if(towerChange.HasValue || poleAllowed!=valid || !System.Nullable.Equals(poleChange,change)) drawnGrid=null;
            towerChange=null;
            poleChange=change;
            poleAllowed=valid;
            RefreshPoles();
        }

        public void ShowTurbine(Pole? change,bool valid)
        {
            ClearMachinePlan();
            if(poleChange.HasValue || poleAllowed!=valid || !System.Nullable.Equals(towerChange,change)) drawnGrid=null;
            poleChange=null;
            towerChange=change;
            poleAllowed=valid;
            RefreshPoles();
        }

        bool TowersMatch()
        {
            if(town.Turbines.Count!=builtTowers.Count) return false;
            for(int i=0;i<builtTowers.Count;i++)
                if(builtTowers[i].X!=town.Turbines[i].X || builtTowers[i].Z!=town.Turbines[i].Z) return false;
            return true;
        }

        Mesh PostMesh(int style)
        {
            if(!postModels[style]) postModels[style]=Keep(new BuildingModel().PowerPost(style==1,style==2,style==3));
            return postModels[style];
        }

        Mesh TowerMesh(int style)
        {
            if(!towerModels[style]) towerModels[style]=Keep(new BuildingModel().WindTower(style));
            return towerModels[style];
        }

        (MeshRenderer Stand,Transform Rotor) MakeTower(int style)
        {
            if(!rotorModel) rotorModel=Keep(new BuildingModel().WindRotor());
            var stand=Draw("Wind tower",TowerMesh(style),solidSurface);
            var rotor=Draw("Rotor",rotorModel,solidSurface,stand.transform);
            rotor.transform.localPosition=BuildingModel.RotorHub;
            props.Clear();
            props.SetFloat("_PivotHeight",BuildingModel.RotorHub.y);
            rotor.SetPropertyBlock(props);
            return (stand,rotor.transform);
        }

        RenderTexture windPicture,postPicture;

        internal RenderTexture ConnectionPicture(bool wind)
        {
            var picture=wind ? windPicture : postPicture;
            if(picture && picture.IsCreated()) return picture;
            // RenderStudy consumes its model. Keep these out of the live grid pools.
            var model=wind ? MakeTower(0).Stand : Draw("Power post",PostMesh(0),solidSurface);
            picture=RenderStudy(model.transform,new Vector3(.35f,-.48f,1),PortraitPixels,picture,true);
            if(wind) windPicture=picture;
            else postPicture=picture;
            return picture;
        }

        void ShowTower(Pole p,int style)
        {
            if(VisibleTurbines==towers.Count) towers.Add(MakeTower(style));
            var tower=towers[VisibleTurbines++].Stand;
            tower.gameObject.SetActive(true);
            tower.GetComponent<MeshFilter>().sharedMesh=TowerMesh(style);
            tower.transform.position=Ground(p.X,p.Z);
        }

        void RefreshPoles()
        {
            SyncSteam();
            if(!poleChange.HasValue && town.Poles.Count==0 && posts.Count==0 &&
                !towerChange.HasValue && town.Turbines.Count==0 && towers.Count==0 &&
                town.Machines.Count==0 && machinery.Count==0 && !machinePlan.HasValue && VisibleMachines==0) return;
            var grid=town.PowerGrid(poleChange);
            if(grid==drawnGrid && TowersMatch() && MachinesMatch()) return;
            SyncMachines();
            builtTowers.Clear();
            builtTowers.AddRange(town.Turbines);
            drawnGrid=grid;
            foreach(var pool in pools) pool.enabled=false;
            int used=0;
            bool Selected(Pole p) => poleChange is Pole chosen && chosen.X==p.X && chosen.Z==p.Z;
            void Post(Pole p,int style)
            {
                if(style==0 && town.District) style=3;
                var mesh=PostMesh(style);
                if(used==posts.Count) posts.Add(Draw("Power post",mesh,solidSurface));
                var post=posts[used++];
                if(town.District && pools.Count<used) pools.Add(LanternPool(post.transform));
                post.enabled=true;
                post.GetComponent<MeshFilter>().sharedMesh=mesh;
                post.transform.position=Ground(p.X,p.Z);
            }
            foreach(var p in grid.Poles) Post(p,Selected(p) ? poleAllowed ? 1 : 2 : 0);
            // Show the post being reclaimed in red with its wires already lifted.
            if(poleChange is Pole removed && town.HasPole(removed.X,removed.Z)) Post(removed,2);
            for(int i=used;i<posts.Count;i++) posts[i].enabled=false;

            VisiblePoleSpans=0;
            void Span(Pole a,Vector3 end,bool mill,bool proposed,bool device=false)
            {
                if(VisiblePoleSpans==cables.Count)
                    cables.Add(Draw("Copper span",Keep(new Mesh {name="Copper span"}),solidSurface));
                var cable=cables[VisiblePoleSpans++];
                cable.enabled=true;
                // Keep the pivot on explored ground for the shared outdoor discovery shader.
                var origin=Ground(a.X,a.Z);
                cable.transform.position=origin;
                float side=end.x>=origin.x ? 1 : -1;
                var pin=new Vector3(side*BuildingModel.PinX,BuildingModel.PinY,0);
                if(!mill && !device) end+=new Vector3(end.x==origin.x ? pin.x : -pin.x,pin.y,0);
                wireBuilder.Cable(cable.GetComponent<MeshFilter>().sharedMesh,pin,end-origin,mill,proposed);
            }
            foreach(var (a,b) in grid.Spans)
                Span(a,Ground(b.X,b.Z),false,Selected(a) || Selected(b));
            foreach(var (p,mill) in grid.Leads)
            {
                var tap=mill.Kind switch
                {
                    Kind.Blacksmith=>new Vector3(-1.04f,1.66f,1.08f),
                    Kind.Warehouse=>new Vector3(-.4f,3.24f,.96f),
                    Kind.FamilyCottage=>new Vector3(0,3.14f,1f),
                    Kind.Windmill=>new Vector3(0,3.02f,.95f),
                    Kind.Sawmill when mill.DistrictKit=>new Vector3(0,2.35f,.84f),
                    _=>new Vector3(0,2.79f,.5f)
                };
                var socket=Ground(mill.X,mill.Z)+FacingRotation(mill.Facing)*tap;
                Span(p,socket,true,Selected(p));
            }
            VisibleTurbines=0;
            void Tower(Pole t,int style,bool remove=false)
            {
                ShowTower(t,style);
                if(remove || grid.Nearest(t.X,t.Z) is not Pole supply) return;
                Span(supply,Ground(t.X,t.Z)+BuildingModel.TowerTap,false,style==1 || Selected(supply),true);
            }
            foreach(var t in builtTowers)
            {
                bool recovering=towerChange is Pole chosen && chosen.X==t.X && chosen.Z==t.Z;
                Tower(t,recovering ? 2 : 0,recovering);
            }
            if(towerChange is Pole plan && !builtTowers.Contains(plan)) Tower(plan,poleAllowed ? 1 : 2);
            for(int i=VisibleTurbines;i<towers.Count;i++) towers[i].Stand.gameObject.SetActive(false);
            void Device(Machine kind,int x,int z,bool preview,int cells=1)
            {
                if(kind is Machine.Engine or Machine.Boiler) return;
                if(grid.Nearest(x,z) is not Pole supply) return;
                var terminal=YardCentre(kind,x,z)+BuildingModel.YardSocket(kind,cells);
                Span(supply,terminal,false,preview || Selected(supply),true);
            }
            foreach(var m in connectedMachines)
            {
                if(reclaimMachine && m.Cells==1 && machinePlan is { } gone && gone.X==m.X && gone.Z==m.Z) continue;
                Device(m.Kind,m.X,m.Z,false,m.Cells);
            }
            if(!reclaimMachine && machinePlan is { } added) Device(added.Kind,added.X,added.Z,true);
            for(int i=VisiblePoleSpans;i<cables.Count;i++) cables[i].enabled=false;
        }
    }
}
