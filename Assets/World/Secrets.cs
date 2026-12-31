using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh TrailLamp()
        {
            Block(0,.1f,0,.32f,.2f,.32f,Stone);
            Log(Vector3.up*.15f,Vector3.up*2,.082f,Bark,Heart);
            StreetLantern();
            Block(0,1.64f,-.47f,.22f,.21f,.22f,new Color(1,.77f,.32f,.2f));
            return Join("Lantern trail");
        }

        internal Mesh Fiddle()
        {
            Color maple=Dye(0xc57029);
            Nodule(new Vector3(0,.14f,0),new Vector3(.136f,.143f,.053f),maple);
            Nodule(new Vector3(0,.31f,0),new Vector3(.114f,.113f,.048f),maple);
            Block(0,.47f,0,.051f,.37f,.044f,Heart);
            Block(0,.402f,-.043f,.058f,.367f,.018f,Tar);
            Block(0,.184f,-.055f,.092f,.023f,.043f,Trim);
            for(int i=-1;i<=1;i++)
                Block(.014f*i,.363f,-.073f,.005f,.524f,.003f,Trim);
            for(int i=0;i<4;i++) Block(.04f*(i%2==0 ? 1 : -1),.59f+i*.022f,0,.052f,.015f,.022f,Tar);
            Beam(new Vector3(.16f,0,0),new Vector3(.22f,.73f,0),.018f,Heart);
            Beam(new Vector3(.177f,0,0),new Vector3(.238f,.73f,0),.008f,Trim);
            return Join("Maple fiddle and bow");
        }

        internal Mesh TravellersTable()
        {
            foreach(float x in new[]{-.31f,.31f})
                Block(x,.18f,0,.09f,.36f,.25f,Tar);
            for(int plank=-2;plank<=2;plank++)
                Block(0,.39f,plank*.096f,.91f,.08f,.094f,Weather(Pine));
            Block(0,.434f,0,.92f,.01f,.195f,Trim);
            for(int side=-1;side<=1;side+=2)
            {
                Block(0,.441f,side*.074f,.92f,.006f,.015f,Red);
                Block(side*.458f,.319f,0,.012f,.233f,.195f,Trim);
                for(int stripe=-1;stripe<=1;stripe+=2)
                    Block(side*.465f,.319f,stripe*.074f,.005f,.233f,.015f,Red);
            }
            for(int i=-1;i<=1;i+=2)
            {
                Block(i*.23f,.456f,0,.28f,.045f,.24f,Trim);
                Log(new Vector3(i*.23f-.095f,.521f,0),new Vector3(i*.23f+.095f,.521f,0),.061f,Ochre,Gold);
                for(int slash=-1;slash<=1;slash++)
                    Board(new Vector3(i*.23f+slash*.048f,.58f,0),new Vector3(.012f,.008f,.061f),Gold,Quaternion.Euler(0,20,0));
            }
            return Join("Supper for travellers");
        }

        internal Mesh RuinedGate(float depth,int seed)
        {
            var moss=Dye(0x788647);
            var random=new System.Random(seed);
            for(float y=-.09f;y> -depth-.18f;y-=.18f)
                for(int i=-2;i<=2;i++)
                    Block(i*.39f,y,Centre,.385f,.177f,1.39f,Weather(Slate));
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*.61f;
                Block(x,.1f,.32f,.58f,.2f,.58f,Slate);
                for(int j=0;j<5;j++)
                    Block(x,.33f+j*.26f,.32f,.43f,.25f,.46f,Weather(Stone));
                Block(x,1.55f,.32f,.56f,.13f,.56f,Slate);
                for(int j=0;j<3;j++)
                {
                    int courses=random.Next(1,5);
                    float z=.71f+j*.18f;
                    for(int k=0;k<courses;k++)
                        Block(x,.11f+k*.22f,z,.4f,.21f,.17f,Weather(Stone));
                    Block(x,courses*.22f,z,.41f,.045f,.18f,moss);
                }
            }
            Block(0,1.75f,.32f,1.87f,.27f,.52f,Weather(Stone));
            Block(0,1.74f,.32f,.32f,.4f,.58f,Slate);
            Block(0,1.74f,.32f,.09f,.23f,.6f,Gold);
            Block(.54f,1.92f,.33f,.76f,.09f,.56f,moss);
            for(int i=0;i<5;i++)
                Board(new Vector3((i-2)*.34f,.09f,1.02f),new Vector3(.3f,.19f,.29f),
                    Weather(Slate),Quaternion.Euler(0,random.Next(-25,26),0));
            return Join("Ancient gate");
        }

        void AppleTree(float x,float z,float size)
        {
            Vector3 At(float dx,float y,float dz) => new Vector3(x,0,z)+new Vector3(dx,y,dz)*size;
            Log(At(0,-.24f,0),At(.08f,1.28f,0),.097f*size,Bark,Pine);
            for(int i=0;i<5;i++)
            {
                float a=i*2.4f, dx=.35f*Cos(a), dz=.34f*Sin(a),y=1.1f+.14f*i;
                Log(At(.02f,.56f,0),At(dx,y,dz),.048f*size,Bark,Bark);
                Nodule(At(dx,y,dz),new Vector3(.49f,.41f,.46f)*size,Weather(i%2==0 ? Dye(0x779332) : Dye(0x506f31)),true);
                for(int j=-1;j<=1;j++)
                {
                    float b=a+.83f*j;
                    Nodule(At(dx+.44f*Cos(b),y-.13f,dz+.42f*Sin(b)),Vector3.one*.078f*size,Weather(Dye(0xda3722)));
                }
            }
        }

        internal Mesh TrailScene(Secret kind)
        {
            if(kind==Secret.Orchard)
            {
                AppleTree(-.65f,.38f,1.1f);
                AppleTree(.69f,.84f,.82f);
                for(int i=0;i<3;i++)
                    Block(.62f,.09f+.082f*i,-.12f,.62f,.078f,.41f,Weather(Pine));
                for(int i=0;i<8;i++)
                    Nodule(new(.41f+.138f*(i%4),.33f,-.21f+.16f*(i/4)),Vector3.one*.078f,Weather(Red));
            }
            else if(kind==Secret.Falls)
            {
                for(int i=-2;i<=2;i++)
                    for(int j=0;j<3;j++)
                    {
                        float x=i*.49f,y=.17f+.47f*j;
                        Nodule(new(x,y,.76f),new(.56f,.47f,.51f),Weather(j==2 ? Stone : Slate),true);
                        if(j==2) Nodule(new(x,y+.35f,.83f),new(.51f,.21f,.38f),Weather(Spruce),true);
                    }
                Nodule(new(0,.044f,.04f),new(1.34f,.134f,.86f),Dye(0x289ca5));
                for(int i=-4;i<=4;i++)
                {
                    float x=.121f*i;
                    var water=Weather(i%3==0 ? Dye(0xbdeff2) : Dye(0x5bc0ce));
                    Beam(new(x,1.55f,.81f),new(x,1.55f,.23f),.138f,water);
                    Beam(new(x,1.55f,.23f),new(x,1.22f,.13f),.133f,water);
                    Beam(new(x,1.22f,.13f),new(x,.18f,-.025f),.12f,water);
                    Nodule(new(x,.20f,-.035f),new(.167f,.072f+Roll()*.095f,.19f),Weather(Trim));
                    float a=i*.38f;
                    Nodule(new(1.24f*Sin(a),.12f,-.73f*Cos(a)),new(.25f,.19f,.17f),Weather(Slate),true);
                }
            }
            else if(kind==Secret.Lookout)
            {
                for(int i=0;i<12;i++)
                {
                    float a=i*PI/6;
                    if(i==6) continue;
                    for(int j=0;j<3+(int)(4*(1+Cos(a)));j++)
                    {
                        float b=a+(j%2)*.064f;
                        Board(new(.88f*Sin(b),j*.235f+.09f,.88f*Cos(b)),new(.48f,.226f,.32f),
                            Weather(j%4==0 ? Slate : Stone),Quaternion.Euler(0,b*Rad2Deg,0));
                    }
                }
                Log(new(.38f,1.18f,.76f),new(.38f,3.54f,.76f),.044f,Bark,Heart);
                for(int i=0;i<7;i++)
                    Block(.45f+.097f*i,3.29f-.022f*i,.76f+.052f*Sin(i),.105f,.4f-.05f*i,.061f,i==2 ? Ochre : Red);
                for(int i=0;i<4;i++) Block(0,.09f+.13f*i,-.89f+.29f*i,.59f,.16f,.31f,Weather(Ash));
            }
            else if(kind==Secret.Chest)
            {
                for(int i=0;i<3;i++)
                    Log(new(-.78f,.142f+(i==2?.21f:0),.44f+.24f*(i%2)+(i==2?.12f:0)),
                        new(.64f,.142f+(i==2?.21f:0),.44f+.24f*(i%2)+(i==2?.12f:0)),.126f,Bark,Heart);
                Log(new(-.61f,0,0),new(-.61f,.38f,0),.166f,Bark,Pine);
                Beam(new(-.61f,.37f,0),new(-.79f,.84f,0),.039f,Heart);
                Block(-.66f,.49f,0,.24f,.13f,.069f,Iron);
            }
            else
                for(int i=-3;i<=3;i++)
                {
                    float a=i*PI/4;
                    Nodule(new(.86f*Sin(a),.22f,.86f*Cos(a)),new(.21f,.4f+.13f*Roll(),.19f),Weather(Stone),true);
                }
            return Join(kind.ToString());
        }

        internal Mesh Waystone(bool quiet)
        {
            var moss=Dye(0x687746);
            Block(0,.06f,0,.98f,.15f,.96f,Slate);
            Block(0,.18f,0,.85f,.14f,.84f,Stone);
            Block(0,.89f,0,.67f,1.31f,.67f,Dye(0x58626a));
            Block(0,1.59f,0,.72f,.12f,.72f,Stone);
            Block(0,1.71f,0,.54f,.13f,.54f,Slate);
            Block(0,1.79f,0,.35f,.08f,.36f,moss);
            for(int i=0;i<4;i++)
            {
                var turn=Quaternion.Euler(0,90*i,0);
                Vector3 Face(float x,float y) => turn*new Vector3(x,y,-.342f);
                var ink=quiet ? Stone : Gold;
                Beam(Face(0,.43f),Face(0,1.35f),.048f,ink);
                for(int sign=-1;sign<=1;sign+=2)
                {
                    Beam(Face(0,1.35f),Face(sign*.19f,1.12f),.051f,ink);
                    Beam(Face(0,.97f),Face(sign*.19f,1.12f),.051f,ink);
                    Beam(Face(0,.71f),Face(sign*.17f,.87f),.052f,ink);
                    Board(Face(sign*.293f,.89f),new Vector3(.048f,1.29f,.038f),Slate,turn);
                }
                Board(turn*new Vector3(.2f,.27f,.34f),new Vector3(.29f,.074f,.17f),moss,turn);
            }
            return Join("The pine stone");
        }

        internal Mesh OldTimbers(float depth,float threshold,bool trading=false)
        {
            // Sink courses into the slope under the sill, leaving the gate accessible.
            for(float y=-.09f;y> -depth-.18f;y-=.18f)
            {
                for(int i=0;i<5;i++)
                    Block((i-2)*.39f,y,Centre,.385f,.177f,1.39f,Weather(Slate));
            }
            int steps=CeilToInt(threshold/.18f);
            for(int i=0;i<steps;i++)
            {
                float height=threshold*(steps-i)/steps;
                Block(0,-threshold+height/2,-.33f-i*.145f,.92f,height,.16f,Weather(Stone));
            }
            if(trading)
            {
                for(int i=-1;i<=1;i+=2)
                    Block(i*.92f,.62f,-.89f,.075f,1.45f,.075f,Bark);
                for(int i=-4;i<=4;i++)
                {
                    Color stripe=i%2==0 ? Ochre : Dye(0xffe6b2);
                    Board(new Vector3(i*.24f,1.45f,-.69f),new Vector3(.242f,.06f,.8f),stripe,Quaternion.Euler(-14,0,0));
                    Block(i*.24f,1.29f,-1.07f,.239f,.16f,.05f,stripe);
                }
                return Join("Market awning");
            }
            // Crossed planks over the two side windows distinguish the deserted cabin.
            for(int i=-1;i<=1;i+=2)
            {
                Beam(new Vector3(i*1.04f,.65f,-.21f),new Vector3(i*1.04f,1.4f,.82f),.12f,Bark);
                Beam(new Vector3(i*1.05f,1.41f,-.21f),new Vector3(i*1.05f,.79f,.82f),.09f,Pine);
                Board(new Vector3(i*.66f,.2f,-.66f),new Vector3(.51f,.28f,.42f),Dye(0x64743f),Quaternion.Euler(0,18*i,0));
            }
            return Join("Boarded windows");
        }
    }

    public sealed partial class ValleyWorld
    {
        readonly Transform[] secrets=new Transform[Town.MaxLeads];
        bool quietRune,emptyCache;
        Mesh openCache;
        Mesh OpenCache => openCache ? openCache : openCache=Keep(new BuildingModel().PersonalChest(true));
        public Vector2 SecretPixel(Clue clue) => View.WorldToScreenPoint(Ground(clue.X,clue.Z)+
            View.transform.up*(clue.Kind==Secret.Chest ? .32f : clue.Kind==Secret.Rune ? .74f : 1.1f));

        Transform post,travellersTable,postBeacon,nearTrader;
        public Vector2 PostPixel => View.WorldToScreenPoint(post.position+Vector3.up*1.1f);

        Transform PlaceKeeper(Transform house,int face,string name,string appearance=null)
        {
            var keeper=new ResidentRig(face,appearance ?? name);
            keeper.Pose(0,0,Good.None,0);
            var host=Draw(name,Keep(keeper.Skin),figureKnit).transform;
            host.SetParent(house,false);
            host.localPosition=new Vector3(-.72f,0,-1.23f);
            host.localRotation=Quaternion.Euler(0,150,0);
            return host;
        }

        Transform lanternInn,innEvening;
        readonly GameObject[] trailLights=new GameObject[3];

        void RefreshTrailLights()
        {
            if(!lanternInn) return;
            foreach(var lamp in trailLights)
            {
                var point=lamp.transform.position;
                lamp.SetActive(!town.Occupied(Town.StepArea(RoundToInt(point.x),RoundToInt(-point.z))));
            }
        }
        public Vector2 InnPixel => View.WorldToScreenPoint(Ground(town.InnX,town.InnZ)+Vector3.up*1.1f);

        void ShowLanternInn()
        {
            if(!lanternInn)
            {
                if(!town.Known(town.InnX,town.InnZ)) return;
                lanternInn=FinishedBuilding(Kind.Tavern,town.InnX,town.InnZ);
                lanternInn.name="Lantern Inn";
                terrain.SetVector("_InnGate",new Vector4(town.InnX,town.InnZ+1,1,0));
                var lamp=Keep(new BuildingModel().TrailLamp());
                for(int i=0;i<trailLights.Length;i++)
                {
                    var light=trailLights[i]=Draw("Trail lantern",lamp,solidSurface,lanternInn).gameObject;
                    light.transform.position=Ground(town.InnX+2+4*i,town.InnZ+(i==0 ? 1.4f : i==1 ? -3.55f : -1.02f));
                    if(i!=1) light.transform.rotation=Quaternion.Euler(0,180,0);
                }
                RefreshTrailLights();
                // Borrow a kerchief and coat without adding Edda to the village roster.
                PlaceKeeper(lanternInn,17,"Edda",ResidentRig.EddaModel);
                var table=Draw("Inn table",Keep(new BuildingModel().TravellersTable()),solidSurface,lanternInn).transform;
                table.localPosition=new Vector3(.935f,0,-1.16f);
                table.localRotation=Quaternion.Euler(0,-22,0);
            }
            if(town.InnEvening && !innEvening)
            {
                innEvening=new GameObject("Evening gathering").transform;
                innEvening.SetParent(lanternInn,false);
                var fiddle=Draw("Fiddle",Keep(new BuildingModel().Fiddle()),solidSurface,innEvening).transform;
                fiddle.localPosition=new Vector3(-1.25f,.02f,-1.03f);
                fiddle.localRotation=Quaternion.Euler(14,-18,9);
                // The two visiting traders face each other across the table.
                // Leave the central approach free for Runa.
                var near=nearTrader=PlaceKeeper(innEvening,10,"Travelling surveyor");
                var far=PlaceKeeper(innEvening,11,"Travelling merchant");
                near.localPosition=new Vector3(.39f,0,-1.39f);
                far.localPosition=new Vector3(1.48f,0,-.93f);
                near.localRotation=Quaternion.LookRotation(far.localPosition-near.localPosition);
                far.localRotation=Quaternion.LookRotation(near.localPosition-far.localPosition);
                if(!lanternMesh) lanternMesh=Keep(new BuildingModel().StudyLantern());
                var candle=Draw("Table light",lanternMesh,solidSurface,innEvening).transform;
                candle.localPosition=new Vector3(.935f,.51f,-1.16f);
                candle.localScale=new Vector3(.22f,.36f,.22f);
            }
            if(town.CourtyardLit && (!festival || !festival.gameObject.activeSelf)) Courtyard(2,7,1,true);
            if(festival && !town.InnEvening) festival.gameObject.SetActive(false);
            if(nearTrader) nearTrader.gameObject.SetActive(town.SeatedGuest==null);
            if(innEvening && innEvening.gameObject.activeSelf!=town.InnEvening)
                innEvening.gameObject.SetActive(town.InnEvening);
        }

        Transform meadowMill,meadowWheel,meadowAxle,lostHub;
        BreadWork riverOrder;
        MeshRenderer firstSack,orderedSack;

        void MillBench(bool reduced)
        {
            if(riverOrder==null)
            {
                PrepareMillstone();
                if(!breadShelf) breadShelf=Keep(new BuildingModel().BreadShelf());
                var board=Draw("Flour bench",breadShelf,solidSurface,meadowMill).transform;
                board.localPosition=new Vector3(.98f,0,-.8f);
                firstSack=Draw("Gift",flourSack,solidSurface,board);
                orderedSack=Draw("Order",flourSack,solidSurface,board);
                firstSack.transform.localPosition=new Vector3(-.223f,.352f-flourSack.bounds.min.y,0);
                orderedSack.transform.localPosition=new Vector3(.223f,.352f-flourSack.bounds.min.y,0);
                riverOrder=new BreadWork {
                    Drive=Draw("Runner stone",stone,solidSurface,board),
                    Input=Draw("Ground grain",meal,solidSurface,board)
                };
                riverOrder.Drive.transform.localPosition=new Vector3(.223f,.353f,0);
                riverOrder.Drive.transform.localScale=new Vector3(.5f,1,.5f);
                riverOrder.Input.transform.localPosition=new Vector3(.223f,.473f,0);
            }
            // The gift and the paid batch belong to Nils until Runa takes them.
            firstSack.enabled=!town.MillGift;
            orderedSack.enabled=town.FlourReady;
            var work=riverOrder;
            int ticks=town.GrindingTicks;
            bool running=ticks>1;
            work.Drive.enabled=work.Input.enabled=running;
            var point=new Vector2(town.MillX,town.MillZ+1);
            if(work.Sound && work.Sound.isPlaying && (!running || !audible || WorkVolume(point,null)<=0))
                work.Sound.Stop();
            if(running)
            {
                if(!reduced)
                    work.Drive.transform.localRotation=Quaternion.Euler(0,((float)town.Fraction-ticks)*4.75f,0);
                if(work.Milling && ticks<work.Last)
                    BatchSound(point,null,work,BatchStep.Grinding,ticks);
            }
            work.Step=running ? BatchStep.Grinding : BatchStep.Waiting;
            work.Last=ticks;
        }

#if VALLEY_PROOF
        internal int MillSounds { get; private set; }
        internal Quaternion MillTurn => riverOrder.Drive.transform.localRotation;

        internal void CheckMillBench(bool gift,bool grinding,bool ready)
        {
            if(!meadowWheel || meadowWheel.gameObject.activeSelf!=town.MillRepaired ||
                meadowAxle.gameObject.activeSelf!=town.MillRepaired)
                throw new System.Exception("Wheel and axle");
            if(!town.MillRepaired && riverOrder==null && !gift && !grinding && !ready) return;
            if(riverOrder==null || !firstSack.gameObject.activeInHierarchy ||
                firstSack.enabled!=gift || orderedSack.enabled!=ready ||
                riverOrder.Drive.enabled!=grinding || riverOrder.Input.enabled!=grinding ||
                !grinding && riverOrder.Sound && riverOrder.Sound.isPlaying)
                throw new System.Exception("Mill bench at "+town.Mill+" ticks "+town.GrindingTicks);
        }
#endif

        void ShowMeadowMill(bool reduced)
        {
            if(!meadowMill && town.Known(town.MillX,town.MillZ))
            {
                meadowMill=Structure(Kind.Sawmill,town.MillX,town.MillZ,4,flourMill:true);
                meadowMill.name="Nils's mill";
                PlaceKeeper(meadowMill,4,"Nils");
                meadowWheel=meadowMill.Find("Waterwheel");
                meadowAxle=meadowMill.Find("Axle");
            }
            if(meadowWheel && meadowWheel.gameObject.activeSelf!=town.MillRepaired)
            {
                meadowWheel.gameObject.SetActive(town.MillRepaired);
                meadowAxle.gameObject.SetActive(town.MillRepaired);
            }
            if(meadowMill && town.MillRepaired) MillBench(reduced);
            if(town.PartRecovered)
            {
                if(lostHub && lostHub.gameObject.activeSelf) lostHub.gameObject.SetActive(false);
            }
            else if(!lostHub && town.Known(town.PartX,town.PartZ))
            {
                lostHub=Root("Lost wheel hub",town.PartX,town.PartZ);
                Shadow(lostHub,.4f);
                var part=Draw("Broken spokes",Keep(new BuildingModel().Wheel(true)),solidSurface,lostHub).transform;
                part.localPosition=Vector3.up*.34f;
                part.localRotation=Quaternion.Euler(0,32,15);
            }
        }

        readonly MeshFilter[] woodHerbs=new MeshFilter[9];

        void ShowHerbWood(Transform root,Clue clue)
        {
            Fir(clue.X-.65f,clue.Z-.69f,FirSize(3)).SetParent(root,true);
            Fir(clue.X+.72f,clue.Z-.48f,FirSize(2)).SetParent(root,true);
            for(int i=0;i<woodHerbs.Length;i++)
            {
                float dx=(i%3-1)*.49f+.08f*Sin(i*3),dz=(i/3-1)*.38f+.21f+.07f*Cos(i*4);
                var plant=Draw("Violets",PlantMesh(Crop.Herbs,2),plantSurface,root);
                plant.transform.position=Ground(clue.X+dx,clue.Z+dz);
                plant.transform.localRotation=Quaternion.Euler(0,137*i,0);
                woodHerbs[i]=plant.GetComponent<MeshFilter>();
            }
        }

        void ShowSecrets(bool reduced)
        {
            if(town.OpenMeadow)
            {
                ShowMeadowMill(reduced);
                ShowLanternInn();
            }
            if(!post && town.Known(town.PostX,Town.PostZ))
            {
                int x=town.PostX,z=Town.PostZ;
                post=FinishedBuilding(Kind.Cottage,x,z);
                post.name="Trading post";
                float low=Height(x,z),high=low;
                for(int dz=-1;dz<=1;dz++)
                    for(int dx=-1;dx<=1;dx++)
                    {
                        float h=Height(x+dx,z+dz);
                        low=Min(low,h);
                        high=Max(high,h);
                    }
                post.position=new Vector3(x,high,-z);
                var awning=new BuildingModel().OldTimbers(high-low,high-Height(x,z+1),true);
                Draw("Trading post",Keep(awning),solidSurface,post);
                if(town.OpenMeadow) PlaceKeeper(post,3,"Signe");
            }
            if(post && !postBeacon && town.Beacon is BeaconJob.Lit or BeaconJob.Paid)
            {
                if(!lanternMesh) lanternMesh=Keep(new BuildingModel().StudyLantern());
                postBeacon=Draw("The river lamp",lanternMesh,solidSurface,post).transform;
                postBeacon.localPosition=new Vector3(.74f,1.34f,-1.16f);
                postBeacon.localScale=new Vector3(.44f,.6f,.44f);
            }
            if(town.OpenMeadow && post && town.SupperShared && !travellersTable)
            {
                travellersTable=Draw("Shared supper",Keep(new BuildingModel().TravellersTable()),solidSurface,post).transform;
                travellersTable.localPosition=new Vector3(.81f,0,-1.35f);
            }
            for(int i=0;i<town.LeadCount;i++)
            {
                var clue=town.Lead(i);
                if(!town.Known(clue.X,clue.Z)) continue;
                if(!secrets[i])
                {
                    if(clue.Kind==Secret.Ford)
                    {
                        var stone=secrets[i]=Root("Alder Ford",clue.X,clue.Z);
                        Draw("Bank stone",Keep(new BuildingModel().Waystone(true)),solidSurface,stone);
                    }
                    else if(clue.Kind==Secret.Snowstead)
                    {
                        var inn=secrets[i]=FinishedBuilding(Kind.Tavern,clue.X,clue.Z);
                        inn.name="Snowstead";
                        foreach(int offset in new[]{-2,3})
                        {
                            var house=DrawStructure("Grower’s cottage",StructureMesh(Kind.Cottage,4),inn);
                            house.transform.position=Ground(clue.X+offset,clue.Z);
                            props.Clear();
                            props.SetFloat("_Hall",1);
                            house.SetPropertyBlock(props);
                        }
                        var host=PlaceKeeper(inn,17,"Winter grower","Tyra");
                        host.position=Ground(clue.X+.94f,clue.Z+1.1f);
                        host.localRotation=Quaternion.Euler(0,218,0);
                        var neighbour=PlaceKeeper(inn,14,"Wood seller","Ebbe");
                        neighbour.position=Ground(clue.X-2.36f,clue.Z+1.1f);
                    }
                    else if(clue.Kind==Secret.Abbey)
                    {
                        var abbey=secrets[i]=FinishedBuilding(Kind.School,clue.X,clue.Z);
                        abbey.name="Birch Abbey";
                        var scribe=PlaceKeeper(abbey,4,"Abbey scribe","Nils");
                        scribe.position=Ground(clue.X-.86f,clue.Z+1.12f);
                    }
                    else if(clue.Kind==Secret.Netters)
                    {
                        var hut=secrets[i]=FinishedBuilding(Kind.Fishery,clue.X,clue.Z);
                        hut.name="Reedbank";
                        var mender=PlaceKeeper(hut,14,"Net mender","Ebbe");
                        mender.position=Ground(clue.X-1.23f,clue.Z+.58f);
                        var fisher=PlaceKeeper(hut,17,"River fisher","Tyra");
                        fisher.position=Ground(clue.X+.91f,clue.Z+1.05f);
                        fisher.localRotation=Quaternion.Euler(0,218,0);
                    }
                    else if(clue.Kind is Secret.Cabin or Secret.Ruins)
                    {
                        bool gate=clue.Kind==Secret.Ruins;
                        secrets[i]=gate ? Root("Ancient ruins",clue.X,clue.Z) : FinishedBuilding(Kind.Cottage,clue.X,clue.Z);
                        if(!gate) secrets[i].name="Lost cabin";
                        float low=Height(clue.X,clue.Z),high=low;
                        for(int dz=-1;dz<=1;dz++)
                            for(int dx=-1;dx<=1;dx++)
                            {
                                float h=Height(clue.X+dx,clue.Z+dz);
                                low=Min(low,h);
                                high=Max(high,h);
                            }
                        secrets[i].position=new Vector3(clue.X,high,-clue.Z);
                        var builder=new BuildingModel();
                        var model=gate ? builder.RuinedGate(high-low,town.LayoutSeed) :
                            builder.OldTimbers(high-low,high-Height(clue.X,clue.Z+1));
                        Draw(gate ? "Stone arch" : "Old boards",Keep(model),solidSurface,secrets[i]);
                    }
                    else
                    {
                        bool rune=clue.Kind==Secret.Rune;
                        var root=Root(clue.Kind.ToString(),clue.X,clue.Z);
                        if(clue.Kind==Secret.HerbWood) ShowHerbWood(root,clue);
                        else if(town.OpenMeadow) Draw("Landmark",Keep(new BuildingModel().TrailScene(clue.Kind)),solidSurface,root);
                        if(!rune && clue.Kind!=Secret.Chest)
                        {
                            secrets[i]=root;
                        }
                        else
                        {
                            if(rune) quietRune=town.Rune!=RuneGift.None;
                            var model=new BuildingModel();
                            var mesh=rune ? model.Waystone(quietRune) : model.PersonalChest();
                            secrets[i]=Draw("Find",Keep(mesh),solidSurface,root).transform;
                            if(!rune) secrets[i].localScale=Vector3.one*BuildingModel.OutdoorChestScale;
                        }
                    }
                }
                if(clue.Kind==Secret.HerbWood && town.HerbLesson==HerbChoice.Seeds &&
                    woodHerbs[0].sharedMesh!=PlantMesh(Crop.Herbs,1))
                    foreach(var plant in woodHerbs) plant.sharedMesh=PlantMesh(Crop.Herbs,1);
                if(clue.Kind==Secret.Rune && !quietRune && town.Rune!=RuneGift.None)
                {
                    quietRune=true;
                    secrets[i].GetComponent<MeshFilter>().sharedMesh=Keep(new BuildingModel().Waystone(true));
                }
                if(clue.Kind==Secret.Chest && !emptyCache && town.TreasureTaken)
                {
                    emptyCache=true;
                    secrets[i].GetComponent<MeshFilter>().sharedMesh=OpenCache;
                }
            }
        }
    }
}
