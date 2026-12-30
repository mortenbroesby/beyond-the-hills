using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // Use the fitted structure's local axes, including its hillside offset.
        internal Mesh HouseholdWindows(bool family,int palette,bool shared,bool fitted)
        {
            Color paint=palette switch { 1=>Dye(0x356475), 2=>Dye(0xba7432), _=>Spruce };
            Color petals=palette switch { 1=>Gold, 2=>Trim, _=>Dye(0xee8074) };
            void Dress(Vector3 window,float angle)
            {
                var turn=Quaternion.Euler(0,angle,0);
                void Part(float x,float y,float z,float w,float h,float d,Color dye,float roll=0)
                {
                    Board(window+turn*new Vector3(x,y,z),new Vector3(w,h,d),dye,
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

            // The family porch already has its own boxes. Use the first side
            // bay on both walls so an inset rear stays clear of the bank.
            for(int side=-1;side<=1;side+=2)
                Dress(family ? new Vector3(side*1.306f,.83f,.20f)
                    : new Vector3(-.5f+side*.838f,.77f,Centre),-90*side);
            if(!family) Dress(new Vector3(-.84f,.81f,-.292f),0);
            return Join("Household windows");
        }

        // Floor, lower panelling and woven trim echo the materials outside.
        static (Color floor,Color paint,Color trim) RoomColours(RoomVisit room)
        {
            if(room.Merchant) return (Heart,Dye(0x356066),Ochre);
            if(room.Ruin!=null) return (Ash,Dye(0x405046),Dye(0x956244));
            return room.House.Kind switch {
                Kind.Hall => (Dye(0xc89359),Dye(0x274b62),Red),
                Kind.Longhouse => (Dye(0xc1894f),Dye(0x93531f),Spruce),
                Kind.LoftHouse => (Dye(0xc6a06b),Dye(0x305b60),Ochre),
                Kind.Cottage or Kind.FamilyCottage => (Dye(0xc98950),Spruce,Red),
                Kind.Bakery => (Dye(0xe4b878),Dye(0x9b4833),Ochre),
                Kind.Tavern => (Dye(0xa56643),Dye(0x6e2930),Dye(0x973b3c)),
                Kind.School => (Heart,Dye(0x265453),Dye(0x386281)),
                Kind.Farm => (Dye(0xc59655),Red,Dye(0x707839)),
                Kind.Forager => (Dye(0xb78a58),Spruce,Dye(0x7f943e)),
                Kind.Windmill => (Dye(0xae764b),Slate,Dye(0xa37741)),
                Kind.Kiln => (Dye(0x99624d),Bark,Red),
                Kind.Warehouse => (Dye(0xb38456),Dye(0x3e5e65),Ochre),
                Kind.Carpenter => (Heart,Ochre,Red),
                _ => (Dye(0xb67d48),Bark,Red)
            };
        }

        static bool Masonry(Kind kind) => kind==Kind.Kiln;
        static bool Workshop(Kind kind) => kind is Kind.Windmill or Kind.Kiln or Kind.Carpenter;

        internal Mesh RoomStation(RoomVisit room)
        {
            Kind kind=room.House.Kind;
            // A contrasting plinth marks the exact reserved rectangle from any bearing.
            Block(0,.01f,0,1.49f,.026f,.99f,Masonry(kind)?Iron:Tar);
            Block(0,.027f,0,1.43f,.018f,.93f,Masonry(kind)?Slate:RoomColours(room).trim);
            if(kind is Kind.Bakery or Kind.Windmill)
            {
                // Raised receiving board behind the lower collection shelf.
                for(int end=-1;end<=1;end+=2)
                {
                    float top=end>0 ? .55f : .32f;
                    Block(-.525f,top*.5f,end*.22f,.30f,top,.33f,Bark);
                    Block(-.525f,top-.036f,end*.22f,.397f,.072f,.43f,Heart);
                    Block(-.525f,top-.12f,end*.22f,.31f,.063f,.342f,end>0 ? Red : Slate);
                }
            }
            if(Cutaway(room) && kind==Kind.Windmill) MillBearing();
            return Join("Station plinth");
        }

        internal Mesh RoomEquipment(RoomVisit room)
        {
            Kind kind=room.House.Kind;
            if(room.House.PersonalHome) CabinHearth(room.House);
            else if(Workshop(kind)) WorkshopStation(kind);
            else LifeStation(kind,room.Merchant);
            return Join("Permanent work area");
        }

        void CabinHearth(Site home)
        {
            Block(-.34f,.09f,0,.73f,.12f,.85f,Slate);
            Block(-.34f,.46f,.29f,.63f,.78f,.15f,Tar);
            for(int i=0;i<4;i++)
                for(int side=-1;side<=1;side+=2)
                    Block(-.34f+side*.27f,.21f+i*.155f,.03f,.145f,.15f,.56f,Weather(Ash));
            Block(-.34f,.84f,.03f,.73f,.14f,.67f,Iron);
            Block(-.34f,1.08f,.16f,.48f,.36f,.35f,Slate);
            for(int i=-1;i<=1;i++)
            {
                Block(-.34f+i*.115f,.24f,-.05f,.1f,.12f,.39f,Bark);
                Beam(new(-.34f+i*.11f,.22f,-.31f),new(-.36f+i*.09f,i==0?.61f:.49f,-.26f),.117f,i==0?Ochre:Red);
            }
            if(!home.CabinFurnished) return;
            Color wool=home.Cabin==CabinStyle.Pine ? Spruce : Dye(0x3977ad);
            for(int i=0;i<2;i++)
            {
                Block(.18f+i*.43f,.57f,.34f,.07f,1.08f,.09f,Bark);
                Block(.40f,.60f+i*.34f,.3f,.62f,.075f,.09f,Heart);
                float x=.29f+i*.21f;
                Block(x,.78f,.22f,.054f,1.04f,.05f,Heart);
                Beam(new(x,1.25f,.22f),new(x,1.4f,.22f),.10f,Iron);
            }
            Block(.39f,.24f,-.15f,.52f,.40f,.36f,Bark);
            Block(.39f,.46f,-.15f,.63f,.09f,.47f,Heart);
            Block(.39f,.52f,-.15f,.39f,.025f,.49f,wool);
            Block(.39f,.37f,-.40f,.39f,.32f,.03f,wool);
            Block(.39f,.27f,-.42f,.39f,.035f,.01f,Ochre);
        }

        internal Mesh RoomFloor(RoomVisit room)
        {
            float x=room.Width*.25f,z=room.Rows*.25f;
            var colours=RoomColours(room);
            bool stone=Masonry(room.House.Kind);
            Block(0,-.17f,0,x*2+.2f,.28f,z*2+.2f,Bark);
            int rows=stone ? room.Rows : room.Rows*2;
            float depth=2*z/rows;
            for(int i=0;i<rows;i++)
            {
                float centre=-z+(i+.5f)*depth;
                float start=-x, end=stone ? start+(i%2==0?.5f:1f) : -1.32f+i*1.17f%2.64f;
                while(start<x)
                {
                    Block((start+end)/2,-.038f,centre,end-start-.012f,.076f,depth-.012f,Weather(colours.floor));
                    if(!stone) for(int j=0;j<2;j++)
                        Block(j==0 ? start+.054f : end-.054f,.001f,centre,.021f,.005f,.021f,Heart);
                    start=end;
                    end=stone ? Min(x,end+1) : x;
                }
            }
            for(int side=-1;side<=1;side+=2)
            {
                Block(side*(x+.08f),-.065f,0,.16f,.16f,z*2+.32f,Tar);
                Block(0,-.065f,side*(z+.08f),x*2,.16f,.16f,Tar);
                for(int i=0;i<room.Width;i++)
                    Block((i-room.Width/2)*.5f,-.31f,side*(z+.04f),.49f,.26f,.2f,Weather(Slate));
                for(int i=0;i<room.Rows;i++)
                    Block(side*(x+.04f),-.31f,(i-room.Rows/2)*.5f,.2f,.26f,.49f,Weather(Slate));
            }
            if(Cutaway(room)) CutawaySill(x,z);
            if(Cutaway(room) && room.House.Kind==Kind.Windmill) MillHatch();
            int sideDoors=room.House.Kind==Kind.Longhouse ? 1 : 0;
            for(int door=-sideDoors;door<=sideDoors;door++)
                EntryRug(door*RoomVisit.DoorSpacing*.5f,.29f-z,colours.trim);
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

        internal Mesh RoomWall(RoomVisit room,int side)
        {
            bool doorway=side==2, curtains=room.House.Kind is Kind.Cottage or Kind.Tavern or Kind.LoftHouse or Kind.Longhouse || room.Merchant;
            float half=(side%2==0 ? room.Width : room.Rows)*.25f;
            if(VillageHall(room)) return HallWall(side,half);
            if(Cutaway(room)) return MillWall(side,half);
            var colours=RoomColours(room);
            Kind kind=room.House.Kind;
            Block(0,1.06f,.08f,2*half+.13f,2.16f,.12f,Tar);
            for(int i=0;i<12;i++)
                Block(0,.09f+i*.18f,0,2*half+.02f,.171f,.085f,Weather(i<4 ? colours.paint :
                    Masonry(kind) ? Stone : Color.Lerp(colours.floor,Bark,.28f)));
            Block(0,.1f,-.065f,2*half+.02f,.17f,.11f,Bark);
            Block(0,.72f,-.065f,2*half+.02f,.07f,.09f,Heart);
            Block(0,2.14f,0,2*half+.28f,.15f,.23f,Tar);
            Block(0,2.21f,0,2*half+.26f,.05f,.24f,colours.trim);
            for(int i=-1;i<=1;i+=2)
            {
                Block(i*half,1.07f,0,.2f,2.18f,.21f,Bark);
                Beam(new Vector3(i*(half-.05f),1.6f,-.08f),new Vector3(i*(half-.53f),2.07f,-.08f),.11f,Bark);
            }
            if(side%2==1)
            {
                if(Workshop(kind)) WorkshopFitting(kind,side==1);
                else LifeFitting(kind,side==1,room.Merchant,room.Ruin!=null);
            }
            else if(doorway && kind==Kind.Warehouse && !room.Merchant)
            {
                // Both braced leaves meet behind the winch aisle.
                Block(0,.98f,-.11f,2.44f,1.96f,.14f,Tar);
                for(int sign=-1;sign<=1;sign+=2)
                {
                    for(int i=0;i<6;i++) Block(sign*(.11f+i*.183f),.93f,-.20f,.172f,1.86f,.061f,Weather(Pine));
                    for(int end=-1;end<=1;end+=2)
                    {
                        Block(.566f*sign,.93f+.74f*end,-.254f,1.08f,.095f,.06f,Heart);
                        Beam(new Vector3(.075f*sign,.93f+.74f*end,-.25f),
                            new Vector3(1.05f*sign,.93f-.74f*end,-.25f),.084f,Heart);
                    }
                    Block(.124f*sign,.91f,-.30f,.11f,.214f,.083f,Iron);
                    Block(.124f*sign,.94f,-.35f,.07f,.07f,.06f,Gold);
                }
            }
            else if(doorway)
            {
                int sideDoors=kind==Kind.Longhouse ? 1 : 0;
                for(int door=-sideDoors;door<=sideDoors;door++)
                {
                    float x=door*RoomVisit.DoorSpacing*.5f;
                    Block(x,.92f,-.11f,1.37f,1.84f,.14f,Tar);
                    for(int i=-3;i<=3;i++) Block(x+i*.16f,.86f,-.2f,.151f,1.72f,.06f,Weather(colours.trim));
                    Block(x+.41f,.84f,-.27f,.10f,.12f,.1f,Gold);
                    for(int i=-1;i<=1;i+=2) Block(x-.4f,.91f+i*.6f,-.24f,.32f,.06f,.05f,Iron);
                }
            }
            else
            {
                Block(0,1.32f,-.092f,1.56f,1.16f,.11f,Trim);
                Block(0,1.32f,-.154f,1.39f,1.01f,.03f,Dye(0xb4e3df));
                Block(0,1.32f,-.19f,1.42f,.054f,.06f,Trim);
                for(int i=-1;i<=1;i+=2) Block(i*.227f,1.32f,-.19f,.048f,1.04f,.06f,Trim);
                Block(0,.765f,-.19f,1.8f,.08f,.36f,Heart);
                if(curtains)
                {
                    Block(0,1.95f,-.23f,2.12f,.055f,.065f,Tar);
                    for(int i=-1;i<=1;i+=2)
                    {
                        for(int j=0;j<4;j++) Block(i*(.66f+.09f*j),1.37f,-.25f-.04f*(j%2),.106f,1.13f,.069f,Weather(colours.trim));
                        Block(.79f*i,1.22f,-.32f,.4f,.062f,.064f,Gold);
                    }
                }
                // Little pot and sprigs on the sill.
                Block(-.43f,.896f,-.265f,.21f,.19f,.18f,Red);
                Block(-.43f,.974f,-.265f,.25f,.055f,.21f,Ochre);
                for(int i=-2;i<=2;i++)
                    Beam(new Vector3(-.43f,.99f,-.265f),new Vector3(-.43f+i*.08f,1.25f-Abs(i)*.07f,-.28f-.04f*(i%2)),.07f,Weather(Spruce));
            }
            // Brass wall light with a projecting hook.
            Block(1.43f,1.41f,-.1f,.14f,.38f,.12f,Tar);
            Block(1.43f,1.6f,-.22f,.054f,.06f,.31f,Iron);
            Block(1.43f,1.38f,-.33f,.2f,.31f,.2f,Dye(0xffe491));
            for(int i=-1;i<=1;i+=2) Block(1.43f,1.38f+i*.15f,-.33f,.27f,.061f,.27f,Iron);
            return Join("Cottage wall");
        }

        internal Mesh RoomBed()
        {
            // Pine frame with turned knobs, a linen pillow and striped wool cover.
            foreach(int side in new[]{-1,1})
            {
                Block(.446f*side,.265f,0,.068f,.18f,1.31f,Bark);
                for(int end=-1;end<=1;end+=2)
                {
                    float top=end>0 ? .78f : .52f;
                    Block(.445f*side,top/2,.61f*end,.091f,top,.09f,Pine);
                    Block(.445f*side,top,.61f*end,.113f,.069f,.116f,Ochre);
                }
            }
            Block(0,.46f,.61f,.84f,.38f,.072f,Red);
            Block(0,.66f,.61f,.89f,.064f,.101f,Heart);
            Block(0,.346f,0,.84f,.19f,1.16f,Trim);
            Block(0,.483f,.377f,.62f,.109f,.285f,Dye(0xffedcd));
            Block(0,.446f,-.176f,.89f,.124f,.816f,Dye(0x507987));
            for(int i=0;i<3;i++)
                Block(0,.513f,-.49f+.061f*i,.884f,.012f,.026f,i==1 ? Ochre : Trim);
            Block(0,.502f,.177f,.91f,.079f,.135f,Trim);
            Block(0,.33f,-.61f,.84f,.19f,.069f,Red);
            return Join("Pine bed");
        }
    }
}
