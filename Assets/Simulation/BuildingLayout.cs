namespace Hills
{
    // Static facts only. Outdoor storage still uses room coordinates for its bins.
    internal readonly struct BuildingLayout
    {
        public readonly byte Width,Depth,RoomWidth,RoomRows,Levels,Beds;
        public readonly bool Outdoor;

        BuildingLayout(byte width=Town.Parcel,byte depth=Town.Parcel,byte roomWidth=11,
            byte roomRows=9,byte levels=1,byte beds=0,bool outdoor=false)
        {
            Width=width;
            Depth=depth;
            RoomWidth=roomWidth;
            RoomRows=roomRows;
            Levels=levels;
            Beds=beds;
            Outdoor=outdoor;
        }

        static readonly BuildingLayout[] Layouts = CreateLayouts();

        public static BuildingLayout For(Kind kind) =>
            (uint)kind < (uint)Layouts.Length ? Layouts[(int)kind] : Describe(kind);

        static BuildingLayout[] CreateLayouts()
        {
            var layouts = new BuildingLayout[(int)Kind.Sauna + 1];
            for (int i = 0; i < layouts.Length; i++) layouts[i] = Describe((Kind)i);
            return layouts;
        }

        static BuildingLayout Describe(Kind kind) => kind switch
        {
            Kind.Hall => new BuildingLayout(width:5,depth:6,roomWidth:19,roomRows:18),
            Kind.Sauna or Kind.Woodcutter or Kind.Quarry or Kind.Blacksmith => new BuildingLayout(outdoor:true),
            Kind.Sawmill => new BuildingLayout(width:5,roomWidth:19,outdoor:true),
            Kind.Farm => new BuildingLayout(depth:2,roomWidth:13),
            Kind.Windmill => new BuildingLayout(roomWidth:7),
            Kind.Cottage => new BuildingLayout(width:2,roomWidth:9,beds:2),
            Kind.Fishery => new BuildingLayout(roomWidth:7,roomRows:7,outdoor:true),
            Kind.Warehouse => new BuildingLayout(width:4,depth:4,roomWidth:15,roomRows:13),
            Kind.Kiln => new BuildingLayout(roomWidth:9,roomRows:7),
            Kind.HaulingPost => new BuildingLayout(roomRows:7,outdoor:true),
            Kind.Tavern => new BuildingLayout(roomWidth:13),
            Kind.Forester => new BuildingLayout(roomWidth:9,outdoor:true),
            Kind.FamilyCottage => new BuildingLayout(depth:4,roomWidth:13,beds:4),
            Kind.Longhouse => new BuildingLayout(width:5,roomWidth:19,beds:6),
            Kind.LoftHouse => new BuildingLayout(levels:3,beds:6),
            Kind.Forager => new BuildingLayout(roomWidth:7,roomRows:7),
            _ => new BuildingLayout(width:Town.Parcel)
        };
    }
}
