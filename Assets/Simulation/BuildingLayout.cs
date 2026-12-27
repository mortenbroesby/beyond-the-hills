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

        public static BuildingLayout For(Kind kind) => kind switch
        {
            Kind.Hall => new BuildingLayout(roomWidth:13,roomRows:11),
            Kind.Woodcutter or Kind.Quarry => new BuildingLayout(outdoor:true),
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
            Kind.FamilyCottage => new BuildingLayout(roomWidth:13,beds:4),
            Kind.Longhouse => new BuildingLayout(width:5,roomWidth:19,beds:6),
            Kind.LoftHouse => new BuildingLayout(levels:3,beds:6),
            Kind.Forager => new BuildingLayout(roomWidth:7,roomRows:7),
            _ => new BuildingLayout(width:Town.Parcel)
        };
    }
}
