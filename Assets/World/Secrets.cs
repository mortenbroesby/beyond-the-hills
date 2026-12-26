using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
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
        readonly Transform[] secrets=new Transform[Town.LeadCount];
        bool quietRune,emptyCache;
        Mesh openCache;
        Mesh OpenCache => openCache ? openCache : openCache=Keep(new BuildingModel().PersonalChest(true));
        public Vector2 SecretPixel(Clue clue) => View.WorldToScreenPoint(Ground(clue.X,clue.Z)+
            View.transform.up*(clue.Kind is Secret.Cabin or Secret.Ruins ? 1.1f : clue.Kind==Secret.Rune ? .74f : .32f));

        Transform post,travellersTable,postBeacon,nearTrader;
        public Vector2 PostPixel => View.WorldToScreenPoint(post.position+Vector3.up*1.1f);

        Transform PlaceKeeper(Transform house,int face,string name,string appearance=null)
        {
            var keeper=new ResidentRig(face,appearance ?? name);
            keeper.Pose(0,0,Good.None,0);
            var host=Draw(name,Keep(keeper.Skin),figureKnit).transform;
            if((name=="Signe" || name=="Nils" || name=="Edda") && !hosts.ContainsKey(name))
                hosts[name]=CapturePortrait(host.gameObject,keeper);
            host.SetParent(house,false);
            host.localPosition=new Vector3(-.72f,0,-1.23f);
            host.localRotation=Quaternion.Euler(0,150,0);
            return host;
        }

        Transform lanternInn,innEvening;
        public Vector2 InnPixel => View.WorldToScreenPoint(Ground(town.InnX,town.InnZ)+Vector3.up*1.1f);

        void ShowLanternInn()
        {
            if(!lanternInn)
            {
                if(!town.Known(town.InnX,town.InnZ)) return;
                lanternInn=FinishedBuilding(Kind.Tavern,town.InnX,town.InnZ);
                lanternInn.name="Lantern Inn";
                terrain.SetVector("_InnGate",new Vector4(town.InnX,town.InnZ+1,1,0));
                // Borrow a kerchief and coat without adding Edda to the village roster.
                PlaceKeeper(lanternInn,17,"Edda","Dagny");
                var table=Draw("Inn table",Keep(new BuildingModel().TravellersTable()),solidSurface,lanternInn).transform;
                table.localPosition=new Vector3(.935f,0,-1.16f);
                table.localRotation=Quaternion.Euler(0,-22,0);
            }
            if(town.InnEvening && !innEvening)
            {
                innEvening=new GameObject("Evening gathering").transform;
                innEvening.SetParent(lanternInn,false);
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
            if(nearTrader) nearTrader.gameObject.SetActive(town.SeatedGuest==null);
            if(innEvening && innEvening.gameObject.activeSelf!=town.InnEvening)
                innEvening.gameObject.SetActive(town.InnEvening);
        }

        Transform meadowMill,meadowWheel,meadowAxle,lostHub;

        void ShowMeadowMill()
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

        void ShowSecrets()
        {
            if(town.OpenMeadow)
            {
                ShowMeadowMill();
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
            for(int i=0;i<Town.LeadCount;i++)
            {
                var clue=town.Lead(i);
                if(!town.Known(clue.X,clue.Z)) continue;
                if(!secrets[i])
                {
                    if(clue.Kind is Secret.Cabin or Secret.Ruins)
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
                        var root=Root(rune ? "Carved stone" : "Hidden cache",clue.X,clue.Z);
                        if(rune) quietRune=town.Rune!=RuneGift.None;
                        var model=new BuildingModel();
                        var mesh=rune ? model.Waystone(quietRune) : model.PersonalChest();
                        secrets[i]=Draw("Find",Keep(mesh),solidSurface,root).transform;
                        if(!rune) secrets[i].localScale=Vector3.one*1.35f;
                    }
                }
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
