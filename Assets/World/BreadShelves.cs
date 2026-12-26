using System.Collections.Generic;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        sealed class Shelf
        {
            public Site Site;
            public Transform Board;
            public MeshRenderer Fire;
            public bool Input;
            public Good Good,Last;
            public int Count;
            public readonly List<MeshFilter> Pieces=new();
        }

        Mesh breadShelf;
        readonly List<Shelf> shelves=new();

        void AddShelf(Transform house,Site site,bool input)
        {
            if(!breadShelf) breadShelf=Keep(new BuildingModel().BreadShelf());
            var board=Draw("Loading bench",breadShelf,solidSurface,house).transform;
            bool hall=site.Kind==Kind.Hall;
            bool mill=site.Kind==Kind.Windmill;
            // Keep the doorway, rotating sails and oven mouth clear.
            board.localScale=hall ? new Vector3(.84f,.84f,.49f) : Vector3.one*(mill ? .82f : .92f);
            board.localPosition=new Vector3((input ? -1 : 1)*(mill ? 1.06f : .94f),0,hall ? -.665f : -.49f);
            if(site.Kind==Kind.Farm)
            {
                board.localScale=Vector3.one*.63f;
                board.localPosition=new Vector3(1.055f,0,-.685f);
            }
            if(input && site.Kind==Kind.Bakery)
            {
                board.localPosition=new Vector3(-1.37f,0,.32f);
                board.localRotation=Quaternion.Euler(0,90,0);
            }
            var shelf=new Shelf {Site=site,Board=board,Input=input};
            if(site.Kind==Kind.Bakery && !input)
            {
                shelf.Fire=DrawFire(house);
                shelf.Fire.transform.localPosition=new Vector3(-.8f,.46f,-.635f);
                shelf.Fire.transform.localScale=new Vector3(.45f,.202f,1);
            }
            shelves.Add(shelf);
        }

        // Inputs remain at the workplace until the batch finishes. ReadyCount
        // changes on pickup, including when the producer carries the first unit.
        (Good first,Good last,int count) ShelfContents(Shelf shelf,int bread)
        {
            var site=shelf.Site;
            if(site.Kind==Kind.Hall)
                return (Good.Bread,Good.Bread,Mathf.Clamp(bread-(shelf.Input ? 0 : 2),0,2));
            if(!shelf.Input) return (site.Ready,site.Ready,site.ReadyCount);
            if(site.Kind==Kind.Windmill) return (Good.Grain,Good.Grain,site.Stores[(int)Good.Grain]);
            // Switching recipes can leave biscuit ingredients beside a fresh sack.
            int flour=site.Stores[(int)Good.Flour],loaves=site.Stores[(int)Good.Bread];
            return (Good.Bread,flour>0 ? Good.Flour : Good.Bread,flour+loaves);
        }

#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
        public void VerifyBreadShift(bool reduced)
        {
            int active=0,display=0;
            foreach(var shelf in shelves)
            {
                if(shelf.Fire && shelf.Fire.enabled!=town.Baking(shelf.Site)) throw new System.Exception("Oven fire");
                for(int n=0;n<shelf.Pieces.Count;n++)
                {
                    var unit=shelf.Pieces[n];
                    if(!unit.gameObject.activeInHierarchy) continue;
                    if(unit.sharedMesh!=SolidLoad(n==shelf.Count-1 ? shelf.Last : shelf.Good)) throw new System.Exception("Wrong item on shelf");
                    active++;
                }
            }
            int smokeCount=0;
            foreach(var s in town.Sites)
            {
                if(!s.Complete) continue;
                if(s.Kind==Kind.Hall) { display+=Mathf.Min(4,town.Available(Good.Bread)); smokeCount++; }
                if(s.Kind is Kind.Farm or Kind.Windmill or Kind.Bakery)
                    display+=s.ReadyCount+s.Stores[(int)Good.Grain]+s.Stores[(int)Good.Flour]+s.Stores[(int)Good.Bread];
                if(town.Baking(s)) smokeCount++;
            }
            if(active!=display) throw new System.Exception($"Shelf units {active} expected {display}");
            foreach(var walker in walkers)
            {
                var good=walker.Resident.Cargo;
                if(good is not (Good.Grain or Good.Flour or Good.Bread or Good.Biscuit)) continue;
                if(walker.Solid.transform.localScale!=Vector3.one*(good==Good.Bread ? .68f : 1))
                    throw new System.Exception("Wrong load size "+good);
                if(!walker.Solid.enabled || walker.Bundle.enabled || walker.Filter.sharedMesh!=SolidLoad(good))
                    throw new System.Exception("Wrong carried mesh "+good);
            }
            UpdateAtmosphere(0,reduced,false);
            int visible=0;
            foreach(var chimney in chimneys) if(chimney.enabled) visible++;
            if(visible!=(reduced ? 0 : smokeCount))
                throw new System.Exception("Idle or missing smoke");
        }
#endif

        void ShowBread()
        {
            int bread=town.Available(Good.Bread);
            for(int i=shelves.Count-1;i>=0;i--)
            {
                var shelf=shelves[i];
                if(!shelf.Board || !shelf.Board.gameObject.activeInHierarchy) { shelves.RemoveAt(i); continue; }
                if(shelf.Fire) shelf.Fire.enabled=town.Baking(shelf.Site);
                var (good,last,count)=ShelfContents(shelf,bread);
                if(count==shelf.Count && good==shelf.Good && last==shelf.Last) continue;
                shelf.Count=count;
                shelf.Good=good;
                shelf.Last=last;
                while(shelf.Pieces.Count<count)
                    shelf.Pieces.Add(Draw("Stock unit",SolidLoad(last),solidSurface,shelf.Board).GetComponent<MeshFilter>());
                for(int n=0;n<shelf.Pieces.Count;n++)
                {
                    var unit=shelf.Pieces[n];
                    unit.gameObject.SetActive(n<count);
                    if(n>=count) continue;
                    var item=n==count-1 ? last : good;
                    var mesh=unit.sharedMesh=SolidLoad(item);
                    float scale=count==3 ? .59f : count==2 && item==Good.Bread ? .85f : 1;
                    unit.transform.localScale=Vector3.one*scale;
                    unit.transform.localPosition=new Vector3((n-(count-1)*.5f)*(.92f/count),
                        .352f-mesh.bounds.min.y*scale,0);
                }
            }
        }
    }
}
