using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // Use the fitted structure's local axes, including its hillside offset.
        internal Mesh HouseholdWindows(Kind kind,int palette,bool shared,bool fitted)
        {
            Color paint=palette switch { 1=>Dye(0x356475), 2=>Dye(0xba7432), _=>Spruce };
            Color petals=palette switch { 1=>Gold, 2=>Trim, _=>Dye(0xee8074) };
            void Dress(Vector3 window,float angle,float scale=1)
            {
                var turn=Quaternion.Euler(0,angle,0);
                void Part(float x,float y,float z,float w,float h,float d,Color dye,float roll=0)
                {
                    Board(window+turn*new Vector3(x,y,z)*scale,new Vector3(w,h,d)*scale,dye,
                        turn*Quaternion.Euler(0,0,roll));
                }
                foreach(int side in new[]{-1,1})
                {
                    float x=side*.274f;
                    Part(x,0,0,.16f,.45f,.044f,paint);
                    foreach(float y in new[]{-.146f,.146f})
                        Part(x,y,-.027f,.156f,.03f,.018f,Weather(Heart));
                    Part(x,0,-.027f,.058f,.058f,.016f,Trim,45);
                }
                if(shared)
                {
                    Part(0,-.285f,-.127f,.52f,.121f,.14f,Bark);
                    Part(0,-.233f,-.199f,.54f,.031f,.024f,Heart);
                    for(int i=-2;i<=2;i++)
                    {
                        float y=-.188f+.045f*Roll();
                        Part(i*.097f,y,-.155f,.111f,.096f,.104f,Weather(Spruce),22*i);
                        Part(i*.097f,y+.046f,-.203f,.063f,.059f,.054f,i%2==0 ? petals : Trim,32*i);
                    }
                }
                if(fitted)
                {
                    Part(0,.313f,-.06f,.76f,.069f,.125f,paint);
                    Part(0,.355f,-.06f,.81f,.029f,.15f,Trim);
                    for(int i=-3;i<=3;i++)
                        Part(i*.101f,.308f,-.128f,.042f,.042f,.019f,i%2==0 ? Gold : Trim,45);
                }
            }

            if(kind==Kind.Longhouse)
            {
                // Both gables and the sheltered bays between the three doors.
                for(int side=-1;side<=1;side+=2)
                {
                    Dress(new Vector3(side*2.269f,.796f,.67f),-90*side);
                    Dress(new Vector3(side*.75f,.815f,.028f),0,.82f);
                }
            }
            else if(kind==Kind.LoftHouse)
            {
                // Leave the entire stair wall free. Centre the trim before the shell shift.
                for(int level=0;level<2;level++)
                {
                    float y=LoftFloor+(level+.5f)*LoftStorey;
                    Dress(new Vector3(-.906f-LoftOffset,y,Centre),90);
                    if(level==0) Dress(new Vector3(-.394f-LoftOffset,y,-.287f),0,.95f);
                    else for(int side=-1;side<=1;side+=2)
                        Dress(new Vector3(side*.4025f-LoftOffset,y,-.287f),0,.91f);
                }
            }
            else
            {
                // The family porch already has its own boxes. Use the first side
                // bay on both walls so an inset rear stays clear of the bank.
                bool family=kind==Kind.FamilyCottage;
                for(int side=-1;side<=1;side+=2)
                    Dress(family ? new Vector3(side*1.306f,.83f,.20f)
                        : new Vector3(-.5f+side*.838f,.77f,Centre),-90*side);
                if(!family) Dress(new Vector3(-.84f,.81f,-.292f),0);
            }
            return Join("Household windows");
        }

        static (Color floor,Color trim) RoomColours(RoomVisit room) =>
            room.House.IsHome ? HomeColours(room) : VillageHall(room) ? (Dye(0xc89359),Red) :
            (Dye(0xae764b),room.House.Kind==Kind.Windmill ? Dye(0xa37741) : ServicePaint(room.House.Kind));

        internal Mesh RoomStation(RoomVisit room)
        {
            Kind kind=room.House.Kind;
            // A contrasting plinth marks the exact reserved rectangle from any bearing.
            Block(0,.01f,0,1.49f,.026f,.99f,Tar);
            Block(0,.027f,0,1.43f,.018f,.93f,RoomColours(room).trim);
            if(kind==Kind.Windmill)
            {
                // Raised receiving board behind the lower collection shelf.
                for(int end=-1;end<=1;end+=2)
                {
                    float top=end>0 ? .55f : .32f;
                    Block(-.525f,top*.5f,end*.22f,.30f,top,.33f,Bark);
                    Block(-.525f,top-.036f,end*.22f,.397f,.072f,.43f,Heart);
                    Block(-.525f,top-.12f,end*.22f,.31f,.063f,.342f,end>0 ? Red : Slate);
                }
                MillBearing();
            }
            return Join("Station plinth");
        }

        internal Mesh RoomEquipment(RoomVisit room)
        {
            if(VillageHall(room)) HallStation();
            else if(room.House.Kind==Kind.Windmill) MillStation();
            else if(room.House.CabinFurnished) HomeStation();
            else if(room.House.IsHome) return null;
            else ServiceStation(room.House.Kind);
            return Join("Permanent work area");
        }

        internal Mesh RoomFloor(RoomVisit room)
        {
            float x=room.Width*.25f,z=room.Rows*.25f;
            bool hall=VillageHall(room);
            if(hall)
            {
                HallFoundation();
                float scale=2*x/HallSpan;
                for(int i=0;i<vertices.Count;i++) vertices[i]=(HallPoint(vertices[i])-HallDatum)*scale;
            }
            var colours=RoomColours(room);
            Block(0,-.17f,0,x*2+.2f,.28f,z*2+.2f,Bark);
            int rows=room.Rows*2;
            float depth=2*z/rows;
            for(int i=0;i<rows;i++)
            {
                float centre=-z+(i+.5f)*depth;
                float start=-x, end=-1.32f+i*1.17f%2.64f;
                while(start<x)
                {
                    Block((start+end)/2,-.038f,centre,end-start-.012f,.076f,depth-.012f,Weather(colours.floor));
                    for(int j=0;j<2;j++)
                        Block(j==0 ? start+.054f : end-.054f,.001f,centre,.021f,.005f,.021f,Heart);
                    start=end;
                    end=x;
                }
            }
            if(!hall)
            {
                for(int side=-1;side<=1;side+=2)
                {
                    Block(side*(x+.08f),-.065f,0,.16f,.16f,z*2+.32f,Tar);
                    Block(0,-.065f,side*(z+.08f),x*2,.16f,.16f,Tar);
                    for(int i=0;i<room.Width;i++)
                        Block((i-room.Width/2)*.5f,-.31f,side*(z+.04f),.49f,.26f,.2f,Weather(Slate));
                    for(int i=0;i<room.Rows;i++)
                        Block(side*(x+.04f),-.31f,(i-room.Rows/2)*.5f,.2f,.26f,.49f,Weather(Slate));
                }
                CutawaySill(x,z);
            }
            if(room.House.Kind==Kind.Windmill) MillHatch();
            if(room.House.IsHome) HomeFloor(room,x,z);
            EntryRug(0,.29f-z,colours.trim);
            return Join("Room floor");
        }

        void EntryRug(float x,float entry,Color trim)
        {
            Block(x,.01f,entry,1.18f,.022f,.56f,trim);
            for(int i=-1;i<=1;i+=2)
            {
                Block(x+.51f*i,.026f,entry,.041f,.014f,.56f,Heart);
                Block(x,.025f,entry+i*.20f,1.18f,.012f,.03f,Heart);
            }
            for(int i=-2;i<=2;i++)
                Board(new Vector3(x+i*.18f,.027f,entry),new Vector3(.105f,.014f,.105f),Trim,Quaternion.Euler(0,45,0));
        }

        void ClosedLeaf(float x,float width,float height,Color stain)
        {
            Block(x,height*.5f,0,width,height,.104f,Tar);
            float pitch=width/7;
            for(int i=-3;i<=3;i++)
                Block(x+i*pitch,height*.5f,-.062f,pitch-.009f,height,.045f,Weather(stain));
            for(int side=-1;side<=1;side+=2)
            {
                float y=height*(.5f+side*.331f);
                Block(x-width*.174f,y,-.101f,width*.63f,.076f,.04f,Iron);
                for(int pin=0;pin<3;pin++)
                    Nodule(new(x+width*(pin*.22f-.407f),y,-.126f),new(.019f,.019f,.012f),Ochre);
            }
            Block(x+width*.328f,height*.46f,-.106f,.092f,.173f,.035f,Iron);
            Nodule(new(x+width*.328f,height*.47f,-.152f),new(.052f,.052f,.041f),Gold);
        }

        internal Mesh RoomWall(RoomVisit room,int side)
        {
            float half=(side%2==0 ? room.Width : room.Rows)*.25f;
            if(room.House.IsHome) return HomeWall(room,side,half);
            if(VillageHall(room)) return HallWall(side,half);
            return room.House.Kind==Kind.Windmill ? MillWall(side,half) : ServiceWall(room.House.Kind,side,half);
        }
    }
}
