using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh DiningTerrace()
        {
            for(int i=-1;i<=1;i++)
                Block(i/3f,-.5f,0,.331f,1,1,Weather(Ash));
            return Join("Dining terrace");
        }

        // Low, overlapping sprays. One shared mesh per colour, without the
        // berries that identify the forager’s working patches.
        internal Mesh MeadowShrub(bool hazel)
        {
            var shade=Dye(hazel ? 0x42612b : 0x204f40);
            var sun=Dye(hazel ? 0xb9c955 : 0x80b455);
            for(int i=0;i<8;i++)
            {
                float a=i*2.4f,r=.12f*Sqrt(i);
                var crown=new Vector3(Cos(a)*r,.37f-r*.54f+.08f*Roll(),Sin(a)*r);
                Nodule(crown,new Vector3(.23f,.186f,.22f),Color.Lerp(shade,sun,.18f),true);
                for(int j=0;j<14;j++)
                {
                    float angle=j*2.4f+a, up=Roll();
                    var outward=new Vector3(Cos(angle),0,Sin(angle));
                    var basePoint=crown+outward*(.175f-.11f*up)+Vector3.up*(up*.17f-.035f);
                    var tip=basePoint+outward*.135f+Vector3.up*(.05f+.055f*Roll());
                    var side=Vector3.Cross(outward,Vector3.up)*.061f;
                    var fold=(basePoint+tip)*.5f-Vector3.up*.015f;
                    int first=vertices.Count;
                    vertices.Add(basePoint); vertices.Add(fold+side); vertices.Add(tip); vertices.Add(fold-side);
                    var leaf=Weather(Color.Lerp(shade,sun,.16f+.79f*up));
                    colours.Add(leaf*.72f); colours.Add(leaf); colours.Add(leaf*1.12f); colours.Add(leaf);
                    triangles.Add(first); triangles.Add(first+1); triangles.Add(first+2);
                    triangles.Add(first); triangles.Add(first+2); triangles.Add(first+3);
                }
            }
            return Join(hazel ? "Hazel" : "Willow");
        }

        internal Mesh GatheringFlags()
        {
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*1.27f;
                Block(x,.86f,.52f,.064f,1.72f,.064f,Pine);
                Block(x,1.46f,.52f,.31f,.05f,.08f,Heart);
                float lamp=x-side*.14f;
                Block(lamp,1.29f,.52f,.15f,.23f,.15f,Glass);
                for(int cap=-1;cap<=1;cap+=2)
                    Block(lamp,1.29f+cap*.119f,.52f,.19f,.04f,.19f,Tar);
                Nodule(new Vector3(x,1.73f,.52f),Vector3.one*.071f,Gold);
            }
            Vector3 Rope(float x) => new Vector3(x,1.47f+.12f*x*x,.52f);
            for(int i=-5;i<=5;i++)
            {
                var point=Rope(i*.23f);
                Beam(Rope(i*.23f-.115f),Rope(i*.23f+.115f),.016f,Heart);
                var colour=((i+5)%4) switch { 0=>Red,1=>Gold,2=>Blue,_=>Trim };
                for(int j=0;j<5;j++)
                    Block(point.x,point.y-.028f-j*.046f,point.z,.19f-j*.038f,.048f,.019f,colour);
            }
            return Join("First gathering pennants");
        }

        internal Mesh MarketAwning()
        {
            for(int i=-1;i<=1;i+=2)
            for(int j=-1;j<=1;j+=2)
                Block(.32f*i,.56f,.37f*j,.036f,.78f,.036f,Heart);
            for(int i=-3;i<=3;i++)
            {
                Color cloth=i%2==0 ? Dye(0xffedc4) : Dye(0xb64323);
                Block(0,.96f,.14f*i,.92f,.045f,.141f,cloth);
                for(int side=-1;side<=1;side+=2)
                    Block(.443f*side,.89f,.14f*i,.038f,.12f,.141f,cloth);
            }
            for(int i=-1;i<=1;i++)
                Nodule(new Vector3(.16f*i,.36f,0),new Vector3(.15f,.19f,.22f),Weather(Gold));
            return Join("Striped canvas and trade goods");
        }

        internal Mesh DockOre(bool gold)
        {
            for(int i=-1;i<=1;i++)
                Nodule(new Vector3(.105f*i,i==0 ? .141f : .07f,.08f*i),new Vector3(.12f,.079f,.084f),
                    Weather(gold ? Gold : Dye(0x9ebcd0)),true);
            return Join(gold ? "Gold ore" : "Zinc ore");
        }
    }

    public sealed partial class ValleyWorld
    {
        Mesh squareMesh;
        Mesh brokenCart,looseWheels,commonRing;
        MeshRenderer bonfireHearth;
        Transform bonfireFlame,supperTable;
        Mesh supperMesh,flagMesh;
        Transform bunting;
        Transform squarePreview,squareRoot,bonfirePreview;
        int shownVisitor=-1,shownApprentice=-1;
        Mesh visitorCart,visitorWheels,visitorSack;
        Transform roadCart,roadWheels;
        public void PreviewBonfire(int x,int z,bool valid)
        {
            GuideArea(Town.Yard(x,z),valid);
            if(!commonRing) commonRing=Keep(new BuildingModel().FireCircle(true));
            if(!bonfirePreview) bonfirePreview=Draw("Bonfire preview",commonRing,solidSurface).transform;
            bonfirePreview.position=Ground(x,z);
            bonfirePreview.gameObject.SetActive(valid);
        }

        public void PreviewSquare(int x,int z,bool valid)
        {
            GuideArea(Town.Yard(x,z),valid);
            if(!squareMesh) squareMesh=Keep(new BuildingModel().Square());
            if(!squarePreview) squarePreview=Draw("Square preview",squareMesh,solidSurface).transform;
            squarePreview.position=Ground(x,z);
            squarePreview.rotation=FacingRotation(town.SquareFacing(x,z));
            squarePreview.gameObject.SetActive(valid);
        }

        Transform marketStand,marketWheels,cartMerchant;
        public Vector2 MarketPixel => View.WorldToScreenPoint(marketStand.position+Vector3.up*.63f);

        public bool MarketHit(Vector2 point) => marketStand && marketStand.gameObject.activeSelf &&
            Vector2.Distance(point,MarketPixel)<View.pixelHeight*.29f/View.orthographicSize;

        void ShowMarket(bool reduced)
        {
            int x=town.MarketX,z=town.MarketZ;
            bool open=town.MarketOpen && town.Known(x,z);
            if(marketStand)
            {
                marketStand.gameObject.SetActive(open);
                cartMerchant.gameObject.SetActive(open);
            }
            if(!open) return;
            if(!marketStand)
            {
                if(!visitorCart) visitorCart=Keep(new BuildingModel().TrailCart());
                if(!visitorWheels) visitorWheels=Keep(new BuildingModel().TrailWheels());
                marketStand=Root("Travelling market",x,z);
                Draw("Market cart",visitorCart,solidSurface,marketStand);
                Draw("Canopy",Keep(new BuildingModel().MarketAwning()),solidSurface,marketStand);
                marketWheels=Draw("Wheels",visitorWheels,solidSurface,marketStand).transform;
                cartMerchant=PlaceKeeper(transform,11,"Yrsa","Travelling merchant");
            }
            float travel=reduced ? 0 : 1-SmoothStep(0,1,(town.DayTick-800)/100f);
            float side=town.SquareOpen ? 1.25f : 1.65f;
            var bearing=town.SquareOpen ? squareRoot.rotation : Quaternion.identity;
            Vector3 MarketGround(float right,float forward)
            {
                var offset=bearing*new Vector3(right,0,-forward);
                return Ground(x+offset.x,z-offset.z);
            }
            marketStand.position=MarketGround(side+travel*2,1)+Vector3.up*.24f;
            marketStand.rotation=bearing*Quaternion.Euler(0,90,0);
            cartMerchant.position=MarketGround(side-.17f+travel*2,1.67f);
            marketWheels.localRotation=Quaternion.Euler(travel*490,0,0);
        }

        void ShowSquare(bool reduced)
        {
            if(!town.SquareOpen) return;
            if(!squareRoot || shownVisitor!=town.WaitingFace || shownApprentice!=town.ApprenticeFace) ArrangeSquare();
            if(town.VisitingPair)
            {
                float travel=reduced || !town.FamilyMorning ? 0 : 1-SmoothStep(0,1,town.DayTick/100f);
                roadCart.localPosition=new Vector3(-.72f,.25f,-1.02f-travel*1.6f);
                roadWheels.localRotation=Quaternion.Euler(-travel*430,0,0);
            }
            if(town.Gathering && !bunting)
            {
                if(!flagMesh) flagMesh=Keep(new BuildingModel().GatheringFlags());
                bunting=Draw("Ten neighbours",flagMesh,solidSurface,squareRoot).transform;
            }
            if(bunting) bunting.gameObject.SetActive(town.Gathering);
            supperTable.gameObject.SetActive(town.Gathering || town.OpenMeadow && town.InnEvening);
            supperTable.localPosition=town.Gathering ? new Vector3(-.6f,.04f,.55f) : new Vector3(-.72f,.04f,-.37f);
        }

        void ShowBonfire()
        {
            if(!town.BonfireOpen) return;
            if(!bonfireHearth)
            {
                roadChanged=true;
                var circle=Root("Bonfire",town.BonfireX,town.BonfireZ);
                if(!commonRing) commonRing=Keep(new BuildingModel().FireCircle(true));
                bonfireHearth=Draw("Common hearth",commonRing,solidSurface,circle);
                bonfireFlame=DrawFire(bonfireHearth.transform,true).transform;
                bonfireFlame.localPosition=Vector3.up*.21f;
                bonfireFlame.localScale=new Vector3(.72f,.64f,.72f);
            }
            bool lit=town.Hour>=17 && town.Hour<23;
            if(bonfireFlame.gameObject.activeSelf!=lit) bonfireFlame.gameObject.SetActive(lit);
            props.Clear();
            props.SetFloat("_Firelight",lit ? .8f : 0);
            props.SetFloat("_Clock",clock);
            bonfireHearth.SetPropertyBlock(props);
        }

        void ArrangeSquare()
        {
            if(squareRoot) Destroy(squareRoot.gameObject);
            bunting=null;
            shownVisitor=town.WaitingFace;
            shownApprentice=town.ApprenticeFace;
            if(!squareRoot) roadChanged=true;
            var house=squareRoot=Root("Square",town.SquareX,town.SquareZ);
            if(!squareMesh) squareMesh=Keep(new BuildingModel().Square());
            house.localRotation=FacingRotation(town.SquareFacing(town.SquareX,town.SquareZ));
            Draw("Village square",squareMesh,solidSurface,house);
            if(!supperMesh) supperMesh=Keep(new BuildingModel().TravellersTable());
            supperTable=Draw("Bread in the square",supperMesh,solidSurface,house).transform;
            supperTable.localPosition=new Vector3(-.72f,.04f,-.37f);
            supperTable.localRotation=Quaternion.Euler(0,90,0);
            if(!brokenCart) brokenCart=Keep(new BuildingModel().TrailCart(true));
            if(!looseWheels) looseWheels=Keep(new BuildingModel().TrailWheels(true));
            var cart=Draw("Broken cart",brokenCart,solidSurface,house).transform;
            cart.localPosition=new Vector3(-.96f,.16f,.92f);
            cart.localScale=Vector3.one*.78f;
            cart.localRotation=Quaternion.Euler(0,21,-18);
            var wheels=Draw("Loose wheel",looseWheels,solidSurface,house).transform;
            wheels.localPosition=new Vector3(-.96f,.27f,.92f);
            wheels.localScale=cart.localScale;
            wheels.localRotation=Quaternion.Euler(0,21,0);
            if(!town.VisitorWaiting) return;
            var guest=new ResidentRig(town.WaitingFace,town.VisitorName);
            guest.Pose(0,0,Good.None,0);
            var figure=Draw(town.VisitorName+" waiting",Keep(guest.Skin),figureKnit,house).transform;
            figure.localPosition=new Vector3(Town.CarpenterSpot.x,.03f,-Town.CarpenterSpot.z);
            figure.localRotation=Quaternion.Euler(0,-120,0);
            Draw("Travelling bag",basket,figureWood,house).transform.localPosition=new Vector3(.72f,.15f,-.27f);
            if(!town.VisitingPair) return;
            var apprentice=new ResidentRig(town.ApprenticeFace,town.ApprenticeName);
            apprentice.Pose(0,0,Good.None,0);
            var companion=Draw(town.ApprenticeName+" waiting",Keep(apprentice.Skin),figureKnit,house).transform;
            companion.localPosition=new Vector3(Town.ApprenticeSpot.x,.03f,-Town.ApprenticeSpot.z);
            companion.localRotation=Quaternion.Euler(0,78,0);
            if(!visitorCart) visitorCart=Keep(new BuildingModel().TrailCart());
            if(!visitorWheels) visitorWheels=Keep(new BuildingModel().TrailWheels());
            if(!visitorSack) visitorSack=Keep(new BuildingModel().GrainBag());
            roadCart=Draw("Family cart",visitorCart,solidSurface,house).transform;
            roadCart.localRotation=Quaternion.Euler(0,180,0);
            roadCart.localScale=Vector3.one*.73f;
            roadWheels=Draw("Wheels",visitorWheels,solidSurface,roadCart).transform;
            for(int i=-1;i<=1;i+=2)
            {
                var sack=Draw("Luggage",visitorSack,solidSurface,roadCart).transform;
                sack.localScale=Vector3.one*1.4f;
                sack.localPosition=new Vector3(.155f*i,.12f,0);
            }
        }

        public static Rect HarvestCell(int tile)
        {
            // Inset the atlas cells so lower mip levels don't bleed across the gutters.
            return new Rect(tile%4*313.5f+6,tile/4*313.5f+6,301.5f,301.5f);
        }

        Transform Detail(int tile,float x,float z,float width,Transform parent=null)
        {
            var root=Root("Yard detail",x,z);
            if(parent) root.SetParent(parent,true);
            Frame(Draw("Detail",quad,parent ? paint : lowPaint,root),"Harvest",HarvestCell(tile),width,
                new Vector2(.5f,.14f),sway:tile==8 || tile==9 || tile==11 ? .033f : 0,scenery:true);
            if(width>.52f) Shadow(root,width*.38f);
            return root;
        }

        readonly Mesh[] shrubLeaves=new Mesh[2];

        Transform Shrub(float x,float z,System.Random random)
        {
            int variant=random.Next(2);
            if(!shrubLeaves[variant]) shrubLeaves[variant]=Keep(new BuildingModel().MeadowShrub(variant==1));
            var root=Root("Meadow shrub",x,z);
            var leaves=Draw("Leaves",shrubLeaves[variant],solidSurface,root);
            props.Clear();
            props.SetFloat("_Canopy",variant+1);
            leaves.SetPropertyBlock(props);
            root.localRotation=Quaternion.Euler(0,random.Next(360),0);
            float width=.82f+.32f*(float)random.NextDouble();
            root.localScale=new Vector3(width,.6f+.42f*(float)random.NextDouble(),width*.84f);
            Shadow(root,.53f);
            return root;
        }

        void Reeds(System.Random random,int x,int z)
        {
            if(!town.FishingBank(x,z) || town.BridgeChannel(z) || random.Next(3)!=0) return;
            var side=town.CastDirection(x,z);
            var reed=Place(z%3==0 ? "Yard" : "Riverside",3,x+side.x*.21f,z+side.z*.21f,.64f,.22f);
            // RefreshGroves hides these while a deck occupies the bank.
            groves.Add((reed,Town.StepArea(x,z),false));
        }

        bool RouteAt(int x,int z) => town.Road(x,z);

        sealed class Rack
        {
            public Transform House;
            public Site Site;
            public readonly List<Transform> Pieces=new List<Transform>();
            public List<Transform> Stones;
            public int Count=-1,Inputs;
            public FeedRig Feeder;
            public Transform Cut,Chips;
            public Worker Sawyer;
            public Walker Joiner;
            public float FloorOffset;
            public bool Claimed;
            public float Roll=1;
            public int RollFrom;
            public int Stroke,Remaining,LastCut=-1;
            public int[] Displayed;
            public float Arrival;
        }

        readonly List<Rack> racks=new List<Rack>();
        Mesh diningSet;

        // Index zero is iron ore, as in HallSupply. Packed tools follow the goods.
        const int LastGood=(int)Good.Gold;
        readonly int[] dockCounts=new int[LastGood+1+(int)Gear.Lantern];
        readonly float[] dockHeights=new float[6];
        Mesh dockIron,dockZinc,dockGold,dockLamp;

        Mesh DockLoad(int index)
        {
            if(index>LastGood)
                return (Gear)(index-LastGood) switch {
                    Gear.Axe => axe, Gear.Hammer => hammer, Gear.Pickaxe => pickaxe,
                    _ => dockLamp ??= Keep(new BuildingModel().StudyLantern())
                };
            return (Good)index switch {
                Good.None => dockIron ??= Keep(new BuildingModel().CaveOre()),
                Good.Zinc => dockZinc ??= Keep(new BuildingModel().DockOre(false)),
                Good.Gold => dockGold ??= Keep(new BuildingModel().DockOre(true)),
                _ => SolidLoad((Good)index)
            };
        }

        void ShowWarehouse(Rack rack)
        {
            System.Array.Clear(dockCounts,0,dockCounts.Length);
            int total=0;
            foreach(var chest in rack.Site.Chests)
            {
                if(rack.Site.Floor[chest.Cell]!=Furnishing.Store) continue;
                foreach(var slot in chest.Slots)
                {
                    if(slot.Empty) continue;
                    int type=slot.Tool==Gear.None ? (int)slot.Good : LastGood+(int)slot.Tool;
                    dockCounts[type]+=slot.Count;
                    total+=slot.Count;
                }
            }
            bool changed=false;
            for(int i=0;i<dockCounts.Length;i++)
                if(rack.Displayed[i]!=dockCounts[i]) { changed=true; break; }
            if(!changed) return;
            dockCounts.CopyTo(rack.Displayed,0);

            // Two loading platforms, each with room for three columns four high.
            // Show one of each type before repeats, even when the stores are full.
            int count=Min(total,24),columns=count>16 ? 3 : count>8 ? 2 : 1;
            float width=.84f/columns;
            System.Array.Fill(dockHeights,.297f);
            int n=0;
            while(n<count)
            for(int i=0;i<dockCounts.Length && n<count;i++)
            {
                if(dockCounts[i]<=0) continue;
                dockCounts[i]--;
                var mesh=DockLoad(i);
                if(n==rack.Pieces.Count)
                    rack.Pieces.Add(Draw("Warehouse stock",mesh,solidSurface,rack.House).transform);
                var item=rack.Pieces[n];
                item.GetComponent<MeshFilter>().sharedMesh=mesh;
                int stack=n%(columns*2);
                float x=(stack%2==0 ? -1.55f : .75f)+(stack/2-(columns-1)*.5f)*width;
                var bounds=mesh.bounds;
                var size=bounds.size;
                float scale=Min(width/size.x,Min(.31f/size.y,.37f/size.z));
                item.localScale=Vector3.one*scale;
                item.localPosition=new Vector3(x,dockHeights[stack],-.577f)-
                    new Vector3(bounds.center.x,bounds.min.y,bounds.center.z)*scale;
                dockHeights[stack]+=size.y*scale;
                item.gameObject.SetActive(true);
                n++;
            }
            for(;n<rack.Pieces.Count;n++) rack.Pieces[n].gameObject.SetActive(false);
        }

        Mesh feedRail,feedCarriage,feedClaw,feedRoller;
        sealed class FeedRig
        {
            public Transform Carriage,Claw;
            public readonly Transform[] Rollers=new Transform[4];
        }

        FeedRig FitFeeder(Transform house)
        {
            house.Find("Feed lever").gameObject.SetActive(false);
            if(!feedRail) feedRail=Keep(new BuildingModel().FeedRail());
            if(!feedCarriage) feedCarriage=Keep(new BuildingModel().FeedCarriage());
            if(!feedClaw) feedClaw=Keep(new BuildingModel().FeedClaw());
            if(!feedRoller) feedRoller=Keep(new BuildingModel().FeedRoller());
            Draw("Feeder rail",feedRail,solidSurface,house);
            var rig=new FeedRig {
                Carriage=Draw("Feeder carriage",feedCarriage,solidSurface,house).transform,
                Claw=Draw("Log gripper",feedClaw,solidSurface,house).transform
            };
            for(int i=0;i<rig.Rollers.Length;i++)
            {
                var roller=Draw("Powered roller",feedRoller,solidSurface,house).transform;
                roller.localPosition=new Vector3((i<2 ? -1 : 1)*(i%2==0 ? .701f : 1.646f),.526f,.04f);
                rig.Rollers[i]=roller;
            }
            return rig;
        }

        static float PoseFeeder(Rack rack,bool reduced)
        {
            // Drive the whole stroke from the saved simulation tick. Power loss freezes
            // the timber and the mechanism together, including after a checkpoint reload.
            var rig=rack.Feeder;
            float t=reduced ? 0 : (float)rack.Site.FeedTicks/Town.FeedDuration;
            float stroke=InverseLerp(.10f,1,t);
            float distance=Travel(stroke);
            // Grip near the trailing end, release before the saw and return above the next log.
            const float home=-MillDeck-.20f;
            float grip=Min(InverseLerp(0,.10f,t),InverseLerp(.64f,.54f,t));
            float x=SmoothStep(Min(-.29f,home+distance),home,InverseLerp(.66f,1,t));
            rig.Carriage.localPosition=new Vector3(x,1.257f,0);
            rig.Claw.localPosition=new Vector3(x,1.016f-.226f*grip,BladeZ);
            var spin=Quaternion.Euler(0,0,-Rad2Deg*distance/BuildingModel.RollerRadius);
            foreach(var roller in rig.Rollers) roller.localRotation=spin;
            return stroke;
        }

        // One log on the cutting table, then two layers on the infeed deck.
        void ShowTradeRack(Rack rack)
        {
            var site=rack.Site;
            var kind=site.Kind;
            int count=kind switch
            {
                Kind.Hall => Min(4,town.Fish),
                Kind.Sawmill => site.Logs+site.ReadyCount,
                _ => town.Firing(site) ? 1 : 0
            };
            // A fresh rack starts at -1, even when restoring a lit kiln.
            if(kind==Kind.Kiln && rack.Count==0 && count==1)
                TradeContact(TradeSound.Kiln,new Vector2(site.X,site.Z),site);
            if(count==rack.Count && (kind!=Kind.Sawmill || rack.Inputs==site.Logs)) return;
            if(kind==Kind.Sawmill)
            {
                if(rack.Inputs>site.Logs && site.Logs>0) { rack.RollFrom=0; rack.Roll=0; }
                if(rack.Count>=0 && site.ReadyCount>rack.Count-rack.Inputs) rack.Arrival=0;
                else if(site.ReadyCount==0 || rack.Count<0) rack.Arrival=1;
            }
            rack.Count=count;
            rack.Inputs=site.Logs;
            for(int n=0;n<Max(count,rack.Pieces.Count);n++)
            {
                if(n>=count) { rack.Pieces[n].gameObject.SetActive(false); continue; }
                Mesh mesh;
                Vector3 at;
                if(kind==Kind.Hall)
                {
                    mesh=trout;
                    at=new Vector3((n%2-.5f)*.42f,.402f,.19f*(n/2)-.09f);
                }
                else if(kind==Kind.Sawmill)
                {
                    if(n<site.Logs)
                    {
                        mesh=log;
                        at=n==0 ? Vector3.zero : Infeed(n-1);
                    }
                    else
                    {
                        mesh=plank;
                        int slot=n-site.Logs;
                        at=Outfeed(slot);
                    }
                }
                else if(kind==Kind.Kiln) { mesh=log; at=new Vector3(.53f,.315f,-.14f); }
                else { mesh=FurnaceCharge; at=new Vector3(-.608f,.593f,.824f); }
                if(n==rack.Pieces.Count)
                    rack.Pieces.Add(Draw("Delivery",mesh,solidSurface,rack.House).transform);
                var item=rack.Pieces[n];
                item.GetComponent<MeshFilter>().sharedMesh=mesh;
                if(kind==Kind.Hall) item.localRotation=Quaternion.Euler(90,0,0);
                if(kind==Kind.Sawmill)
                {
                    if(n!=0 || site.Logs==0 || rack.Roll==0) item.localRotation=Quaternion.identity;
                    item.localScale=Vector3.one;
                }
                item.localPosition=at;
                item.gameObject.SetActive(true);
            }
        }

#if VALLEY_PROOF
        public void VerifyWarehouse(Site site,params Good[] expected)
        {
            var rack=racks.Find(r=>r.Site==site && r.House && r.House.gameObject.activeInHierarchy);
            if(rack==null || site.Kind!=Kind.Warehouse) throw new System.Exception("Missing warehouse rack");
            var remaining=new List<Mesh>();
            foreach(var good in expected) remaining.Add(DockLoad((int)good));
            foreach(var piece in rack.Pieces)
            {
                if(!piece.gameObject.activeInHierarchy) continue;
                if(!remaining.Remove(piece.GetComponent<MeshFilter>().sharedMesh))
                    throw new System.Exception("Unexpected warehouse goods");
            }
            if(remaining.Count!=0) throw new System.Exception("Missing warehouse goods");
        }

        public void VerifyTrades()
        {
            foreach(var actor in walkers)
            {
                var w=actor.Resident;
                bool atBank=w.Task==Work.Fishing && w.X==w.PickupX && w.Z==w.PickupZ;
                bool chop=w.Task==Work.Chop && w.X==w.PickupX && w.Z==w.PickupZ;
                bool mining=w.Task==Work.Processing && w.Product is Good.Stone or Good.Copper;
                bool firing=w.Task==Work.Fire && town.Firing(town.Sites[w.SiteIndex]);
                bool smith=firing && w.Metal==MetalLoad.Charge && forges[houses[w.SiteIndex]].Time>=0;
                if(firing && (actor.Solid.enabled || actor.Bundle.enabled))
                    throw new System.Exception("Batch still in hands");
                if(mining && (actor.Hammer.enabled || !lifts.Exists(l=>l.operatorAtDrum==w)))
                    throw new System.Exception("Expected a quarry winch operator");
                if(smith && (!actor.Apron || !actor.Apron.enabled || actor.Hammer.enabled))
                    throw new System.Exception("Smith must wear an apron and use the forge hammer");
                Mesh tool=chop ? axe : null;
                if(tool && (!actor.Hammer.enabled || actor.ToolFilter.sharedMesh!=tool))
                    throw new System.Exception("Missing tool "+tool.name);
                Mesh held=w.Task==Work.DeliverFurniture ? flatPack : atBank ? rod : w.Catch ? trout :
                    w.Basket ? willow : w.WoodBasket!=WoodLoad.None ? basket :
                    w.Cargo==Good.Stone ? quarryStone :
                    w.Cargo==Good.Copper ? copperLoad :
                    w.Metal==MetalLoad.Iron ? bars : null;
                if(held && (!actor.Solid.enabled || actor.Filter.sharedMesh!=held || actor.Solid.transform.localScale!=Vector3.one))
                    throw new System.Exception("Missing load "+held.name);
            }
            for(int i=0;i<town.Sites.Count;i++)
            {
                var s=town.Sites[i];
                int Visible(Mesh mesh)
                {
                    int count=0;
                    foreach(var piece in houses[i].GetComponentsInChildren<MeshFilter>())
                        if(piece.sharedMesh==mesh) count++;
                    return count;
                }
                if(!s.Complete)
                {
                    if(Visible(plank)!=BoardsLeft(s)) throw new System.Exception("Staged planks");
                    if(Visible(quarryStone)!=StonesLeft(s)) throw new System.Exception("Staged stone");
                    continue;
                }
                if(s.Kind==Kind.Woodcutter && Visible(log)!=s.Logs)
                    throw new System.Exception("Woodcutter rack does not match stored logs");
                if(s.Kind==Kind.Hall && Visible(trout)!=Min(town.Fish,4)) throw new System.Exception("Fresh fish");
                if(s.Kind==Kind.Sawmill)
                {
                    if(Visible(log)!=s.Logs || Visible(plank)!=s.ReadyCount)
                        throw new System.Exception("Mill stock");
                    if(Visible(feedMesh)!=(s.Feeder ? 0 : 1) || Visible(feedClaw)!=(s.Feeder ? 1 : 0) ||
                        Visible(feedRoller)!=(s.Feeder ? 4 : 0))
                        throw new System.Exception("Mill feeder");
                }
                if(Town.Furnace(s.Kind) && Visible(s.Kind==Kind.Kiln ? log : charge)!=(town.Firing(s) ? 1 : 0))
                    throw new System.Exception("Furnace charge");
            }
        }
#endif

        static Vector3 RackSlot(int index)
        {
            int row=0;
            while(index>=6-row) { index-=6-row; row++; }
            // Fill the centre first so the first delivery clears the corner posts.
            int direction=(6-row)%2==0 ? 1 : -1;
            int col=(5-row)/2 + direction*(index%2==0 ? -index/2 : (index+1)/2);
            // The first row sits on the floor. Each next row nests between
            // the two neighbours below it, just inside the front sill.
            return new Vector3(-.19f+(col+row*.5f-2.5f)*.208f,.347f+row*.18f,-.05f+.006f*(index*3%5));
        }

        void StackLogs(float delta,bool reduced)
        {
            for(int i=racks.Count-1;i>=0;i--)
            {
                var rack=racks[i];
                if(!rack.House || !rack.House.gameObject.activeInHierarchy) { racks.RemoveAt(i); continue; }
                if(!rack.Site.Complete)
                {
                    StageBoards(rack,reduced);
                    continue;
                }
                if(rack.Site.Kind==Kind.Warehouse)
                {
                    ShowWarehouse(rack);
                    continue;
                }
                if(rack.Site.Kind is Kind.Hall or Kind.Sawmill or Kind.Kiln or Kind.Blacksmith)
                {
                    if(rack.Site.Kind==Kind.Sawmill && rack.Count>=0 && rack.Inputs==0 && rack.Site.Logs==1)
                        foreach(var actor in walkers)
                            if(actor.Reach.Site==rack.Site && actor.Reach.Trip==Work.HaulLog &&
                                actor.Reach.Bend>0 && actor.Resident.Cargo==Good.None)
                            { rack.RollFrom=1; rack.Roll=0; }
                    ShowTradeRack(rack);
                    if(rack.Site.Kind==Kind.Sawmill) CutTimber(rack,delta,reduced);
                    continue;
                }
                rack.Claimed=false;
                bool berries=rack.Site.Kind==Kind.Forager;
                int count=berries ? town.WaitingBaskets(rack.Site) : rack.Site.Logs;
                if(count!=rack.Count)
                {
                    while(rack.Pieces.Count<count)
                        rack.Pieces.Add(Draw(berries ? "Berry basket" : "Stored fir",berries ? willow : log,solidSurface,rack.House).transform);
                    for(int n=0;n<rack.Pieces.Count;n++)
                    {
                        rack.Pieces[n].gameObject.SetActive(n<count);
                        if(!berries) rack.Pieces[n].localRotation=StoredDirection;
                        rack.Pieces[n].localPosition=berries ? new Vector3((n-1)*.38f,.569f,-.06f) : RackSlot(n);
                    }
                    rack.Count=count;
                }
            }
        }

        Mesh diningTerrace;

        void SeatDiningSet(Transform house,Transform table,Kind kind)
        {
            // Keep the entire set in the strip beside the walking lane.
            // Between the longhouse steps, or opposite the loft's outside stair.
            var centre=new Vector3(-.96f,0,kind switch {
                Kind.Cottage=>-.58f, Kind.Longhouse=>-1.02f, _=>-.89f
            });
            float low=float.PositiveInfinity, high=float.NegativeInfinity;
            for(int x=-1;x<=1;x++)
            for(int z=-1;z<=1;z++)
            {
                var point=house.TransformPoint(centre+new Vector3(x*.41f,0,z*.19f));
                float ground=Height(point.x,-point.z)-house.position.y;
                low=Min(low,ground);
                high=Max(high,ground);
            }
            centre.y=high+.025f;
            if(!diningTerrace) diningTerrace=Keep(new BuildingModel().DiningTerrace());
            var pad=Draw("Dining terrace",diningTerrace,solidSurface,house).transform;
            pad.localPosition=table.localPosition=centre;
            pad.localScale=new Vector3(.82f,centre.y-low+.075f,.38f);
            table.localScale=Vector3.one*.84f;
        }

        void Outfit(Transform house,Site site)
        {
            if(!site.Complete)
            {
                if(site.Stage<=2)
                    racks.Add(new Rack {House=house,Site=site,FloorOffset=house.Find("Structure")?.localPosition.y ?? 0});
                return;
            }
            if(site.Furnished)
            {
                if(!diningSet) diningSet=Keep(new BuildingModel().DiningSet());
                // Keep the entrance and road clear, even with both apron lanes paved.
                var table=Draw("Table and stools",diningSet,solidSurface,house).transform;
                if(site.HomeBeds>0) SeatDiningSet(house,table,site.Kind);
                else table.localPosition=new Vector3(-.84f,0,site.IsHome ? -.56f : -.62f);
            }
            switch(site.Kind)
            {
                case Kind.Warehouse:
                    racks.Add(new Rack { House=house, Site=site, Displayed=new int[dockCounts.Length] });
                    break;
                case Kind.Forager:
                case Kind.Woodcutter: racks.Add(new Rack { House=house, Site=site }); break;
                case Kind.Sawmill:
                    racks.Add(new Rack { House=house, Site=site, Feeder=site.Feeder ? FitFeeder(house) : null });
                    break;
                case Kind.Kiln:
                case Kind.Blacksmith:
                    racks.Add(new Rack { House=house, Site=site });
                    break;
                case Kind.Farm: AddShelf(house,site,false); break;
                case Kind.Hall:
                    if(!breadShelf) breadShelf=Keep(new BuildingModel().BreadShelf());
                    var tray=Draw("Fresh catch",breadShelf,solidSurface,house).transform;
                    tray.localPosition=new Vector3(-1.50f,0,.32f);
                    tray.localScale=new Vector3(1,1,.65f);
                    tray.localRotation=Quaternion.Euler(0,90,0);
                    racks.Add(new Rack { House=tray,Site=site });
                    goto case Kind.Bakery;
                case Kind.Bakery:
                case Kind.Windmill:
                    AddShelf(house,site,true);
                    AddShelf(house,site,false);
                    break;
            }
        }
    }
}
