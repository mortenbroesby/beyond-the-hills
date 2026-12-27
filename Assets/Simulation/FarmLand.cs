using System;

namespace Hills
{
    public partial class Town
    {
        // Search from the gate out. A compact field keeps walking and fencing short.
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
                        if(yard.Overlaps(area) || !Inside(left,top) || !Inside(left+w-1,top+h-1) || Occupied(area)) continue;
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
            farm.FieldRevision++;
            MapRevision++;
            return true;
        }
    }
}
