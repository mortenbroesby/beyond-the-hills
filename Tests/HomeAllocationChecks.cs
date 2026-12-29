using System;
using System.Linq;
using Hills;

static class HomeAllocationChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    public static void Run()
    {
        var t=new Town();
        t.Workers.Clear();
        foreach(int face in new[]{5,0,1,Worker.HeroFace}) t.Workers.Add(new Worker {Face=face});
        t.Children.Add(new Child {Face=16});
        t.Children.Add(new Child {Face=12});
        t.Sites.Add(new Site {Kind=Kind.Cottage,Complete=true,Cabin=CabinStyle.Pine});
        t.Sites.Add(new Site {Kind=Kind.Longhouse});
        var first=new Site {Kind=Kind.Cottage,Complete=true,Suspended=true};
        var last=new Site {Kind=Kind.Cottage,Complete=true};
        t.Sites.Add(first);
        t.Sites.Add(last);
        int[] priority={16,12,5,0,1};

        // Independently enumerate every legal initial split between two cottages.
        int trials=0;
        for(int code=0;code<243;code++)
        {
            int digits=code;
            int[] addresses=new int[priority.Length];
            for(int i=0;i<addresses.Length;i++,digits/=3) addresses[i]=digits%3;
            if(addresses.Count(x=>x==1)>2 || addresses.Count(x=>x==2)>2) continue;
            long Mask(int number) => priority.Where((_,i)=>addresses[i]==number).Sum(face=>1L<<face);
            first.ResidentFaces=Mask(1);
            last.ResidentFaces=Mask(2);
            Check(t.ValidHomes()==(addresses.Count(a=>a!=0)==4),"Vacancies with unhoused residents");

            for(int number=1;number<=2;number++)
                while(addresses.Count(x=>x==number)<2) addresses[Array.IndexOf(addresses,0)]=number;
            for(int pass=0;pass<2;pass++)
            {
                t.FillHomes();
                Check(first.ResidentFaces==Mask(1) && last.ResidentFaces==Mask(2) &&
                    t.Beds==4 && t.ValidHomes() && t.HomeOf(t.Workers[^1])==null,"Stable allocation "+code);
                for(int i=0;i<priority.Length;i++)
                {
                    var home=i<2 ? t.ChildHome(t.Children[i]) : t.HomeOf(t.Workers[i-2]);
                    Check(home==(addresses[i]==1 ? first : addresses[i]==2 ? last : null),"Lookup "+code);
                }
            }
            trials++;
        }
        t.Workers[^1].Meals.Latest=Plate.Bread;
        Check(!t.ValidHomes(),"Adventurer has separate meals");
        t.Workers[^1].Meals=default;
        first.ResidentFaces=last.ResidentFaces;
        Check(!t.ValidHomes(),"Duplicate household claim");
        Console.WriteLine($"Passed {trials} household splits, vacancy priority and repeat assignment.");
    }
}
