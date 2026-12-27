using System;

namespace Hills
{
    public partial class Town
    {
        // A grass strip between a farmstead and neighbouring yards. This is a
        // siting preference for the mayor, never an obstacle to walking or painting.
        static GridFootprint WithVerge(GridFootprint area) =>
            new GridFootprint(area.GX-Subdivisions,area.GZ-Subdivisions,
                area.Width+2*Subdivisions,area.Height+2*Subdivisions);

        bool CrowdsFarm(GridFootprint margin,Kind project,Site owner=null)
        {
            foreach(var site in Sites)
                if(site!=owner && (project==Kind.Farm || site.Kind==Kind.Farm) &&
                    margin.Overlaps(Yard(site.X,site.Z,site.Kind,site.Facing))) return true;
            return false;
        }

        // Search from the gate out. A compact field keeps walking short.
        // Use the ordinary field validator for both the preview and the actual order.
        CropSquare[] FoodPlot(Site site)
        {
            var yard=Yard(site.X,site.Z,site.Kind,site.Facing);
            bool berries=site.Kind==Kind.Forager;
            for(int count=berries ? 6 : 12;count>=6;count-=6)
            {
                int width=count==12 ? 4 : 3, depth=width-1;
                for(int r=1;r<=5;r++)
                for(int dz=r;dz>=-r;dz--)
                for(int dx=-r;dx<=r;dx++)
                {
                    if(Math.Max(Math.Abs(dx),Math.Abs(dz))!=r) continue;
                    for(int turn=0;turn<2;turn++)
                    {
                        int w=turn==0 ? width : depth,h=turn==0 ? depth : width;
                        int left=site.GateX+dx-w/2, top=site.GateZ+dz-h/2;
                        var area=new GridFootprint(left*Subdivisions,top*Subdivisions,w*Subdivisions,h*Subdivisions);
                        if(yard.Overlaps(area) || !Inside(left,top) || !Inside(left+w-1,top+h-1) || CrowdsSquare(area) || Occupied(area)) continue;
                        if(!berries)
                        {
                            var margin=WithVerge(area);
                            if(CrowdsFarm(margin,site.Kind,site) || FieldIn(margin,site)) continue;
                        }
                        var cells=new CropSquare[count];
                        for(int j=0;j<h;j++)
                        for(int i=0;i<w;i++)
                            cells[j*w+i]=new CropSquare(left+i,top+j);
                        if(CheckField(site,cells,false)==null) return cells;
                    }
                }
            }
            return null;
        }

        bool ReserveGrain(Site farm)
        {
            var cells=FoodPlot(farm);
            if(cells==null) return false;
            farm.Field=cells;
            farm.Beds=new int[farm.Field.Length];
            farm.MayorField=!farm.Complete;
            MapRevision++;
            return true;
        }
    }
}
