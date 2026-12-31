using System.Collections.Generic;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        sealed class Shelf
        {
            public Site Site;
            public BreadWork Work;
            public Transform Board;
            public MeshRenderer Fire,Coals,Oven;
            public MeshRenderer[] Batch;
            public bool Input,HeatSet;
            public bool Counter => Site.Kind==Kind.Bakery && !Input;
            public Good Good;
            public int Count;
            public readonly List<MeshFilter> Pieces=new();
        }

        const float LandingScale=.72f;
        Mesh breadShelf,ovenEmbers;
        readonly List<Shelf> shelves=new();

        void AddShelf(Transform house,Site site,bool input)
        {
            if(!breadShelf) breadShelf=Keep(new BuildingModel().BreadShelf());
            bool counter=site.Kind==Kind.Bakery && !input;
            bool farm=site.Kind==Kind.Farm;
            var board=counter || farm ? new GameObject(farm ? "Grain landing" : "Bakery counter").transform :
                Draw("Loading bench",breadShelf,solidSurface,house).transform;
            if(counter || farm) board.SetParent(house,false);
            bool hall=site.Kind==Kind.Hall;
            bool mill=site.Kind==Kind.Windmill;
            // Keep the doorway, rotating sails and oven mouth clear.
            board.localScale=hall ? new Vector3(.84f,.84f,.49f) : Vector3.one*(mill ? .82f : .92f);
            board.localPosition=new Vector3((input ? -1 : 1)*(hall ? 1.45f : mill ? 1.06f : .94f),0,hall ? -.665f : -.49f);
            if(farm)
            {
                board.localScale=Vector3.one*LandingScale;
                board.localPosition=new Vector3(.514f,BuildingModel.GranaryFloor,BuildingModel.GranaryOffset-.714f);
            }
            if(input && site.Kind==Kind.Bakery)
            {
                board.localPosition=new Vector3(1.37f,0,.32f);
                board.localRotation=Quaternion.Euler(0,90,0);
            }
            var shelf=new Shelf {Site=site,Board=board,Input=input};
            if(counter)
            {
                board.localScale=Vector3.one;
                board.localPosition=new Vector3(-.06f,.319f,-.437f);
                shelf.Oven=house.Find("Structure").GetComponent<MeshRenderer>();
                shelf.Fire=DrawFire(house);
                const float x=BuildingModel.OvenX;
                shelf.Fire.transform.localPosition=new Vector3(x,.476f,-.115f);
                shelf.Fire.transform.localScale=new Vector3(.224f,.146f,1);
                if(!ovenEmbers) ovenEmbers=Keep(new BuildingModel().OvenEmbers());
                shelf.Coals=Draw("Embers",ovenEmbers,solidSurface,house);
                shelf.Coals.transform.localPosition=Vector3.right*x;
                shelf.Batch=new MeshRenderer[3];
                for(int i=0;i<3;i++)
                {
                    var dough=shelf.Batch[i]=Draw("Baking loaf",loaf,solidSurface,house);
                    dough.transform.localPosition=new Vector3(x+(i==2 ? 0 : (i*2-1)*.11f),
                        .45f-loaf.bounds.min.y*.387f,i==2 ? -.21f : -.346f);
                    dough.transform.localScale=Vector3.one*.387f;
                }
            }
            if(counter || (mill && input)) PrepareBench(shelf);
            shelves.Add(shelf);
        }

        // Inputs remain at the workplace until the batch finishes. ReadyCount
        // changes on pickup, including when the producer carries the first unit.
        (Good good,int count) ShelfContents(Shelf shelf,int bread)
        {
            var site=shelf.Site;
            if(site.Kind==Kind.Hall)
                return (Good.Bread,Mathf.Clamp(bread-(shelf.Input ? 0 : 2),0,2));
            if(shelf.Counter)
                return (Good.Bread,site.Ready==Good.Bread ? Mathf.Clamp(site.ReadyCount,0,3) : 0);
            if(!shelf.Input) return (site.Ready,site.ReadyCount);
            var good=site.Kind==Kind.Windmill ? Good.Grain : Good.Flour;
            int units=site.Stores[(int)good];
            if(units>0 && Workbench(site)?.Work.Person!=null) units--;
            return (good,units);
        }

#if VALLEY_PROOF
        // Check the two ends of a bench separately. Adding all visible food
        // together alone would allow an extra sack to mask a missing sheaf.
        void CheckLocalStock(Shelf shelf,int visible)
        {
            var site=shelf.Site;
            var good=site.Ready;
            int units=site.ReadyCount;
            if(site.Kind==Kind.Hall)
            {
                good=Good.Bread;
                int tray=town.Available(good);
                units=shelf.Input ? Mathf.Min(2,tray) : Mathf.Max(0,Mathf.Min(4,tray)-2);
            }
            else if(shelf.Input)
            {
                good=site.Kind==Kind.Windmill ? Good.Grain : Good.Flour;
                units=site.Stores[(int)good];
                var person=town.InsideAtWork(site);
                if(person!=null && person.Task==Work.Processing)
                {
                    if(Workbench(site)?.Work.Person!=person) throw new System.Exception("Missing active input");
                    units--;
                }
            }
            if(visible!=units || visible>0 && shelf.Good!=good)
                throw new System.Exception($"{site.Kind} input={shelf.Input}: {visible} {shelf.Good}, expected {units} {good}");
        }

        public void VerifyBreadShift(bool reduced)
        {
            int active=0,display=0;
            foreach(var shelf in shelves)
            {
                if(shelf.Work?.Person!=null)
                {
                    if(shelf.Work.Input.enabled!=(shelf.Work.Step!=BatchStep.Baking))
                        throw new System.Exception("Missing or repeated batch input");
                    active++;
                }
                if(shelf.Counter)
                {
                    bool hot=town.Baking(shelf.Site);
                    int inside=0;
                    foreach(var piece in shelf.Batch) if(piece.enabled) inside++;
                    if(shelf.Fire.enabled!=hot || shelf.Coals.enabled!=hot ||
                        inside!=(hot && shelf.Work.Person.Timer<=OvenTicks ? OvenCount(shelf.Site) : 0))
                        throw new System.Exception("Oven fire or baking batch");
                }
                int before=active;
                for(int n=0;n<shelf.Pieces.Count;n++)
                {
                    var unit=shelf.Pieces[n];
                    if(!unit.gameObject.activeInHierarchy) continue;
                    if(unit.sharedMesh!=SolidLoad(shelf.Good)) throw new System.Exception("Wrong item on shelf");
                    if(shelf.Site.Kind==Kind.Farm)
                    {
                        var bounds=unit.sharedMesh.bounds;
                        Vector3 foot=shelf.Board.parent.InverseTransformPoint(unit.transform.TransformPoint(
                            new Vector3(bounds.min.x,0,0)));
                        if(foot.x<.34f || foot.x>.73f || Mathf.Abs(foot.y-BuildingModel.GranaryFloor)>.001f ||
                            foot.z<-.63f || foot.z>-.4f) throw new System.Exception("Grain off landing");
                    }
                    active++;
                }
                CheckLocalStock(shelf,active-before);
            }
            int smokeCount=0;
            foreach(var s in town.Sites)
            {
                if(!s.Complete) continue;
                if(s.Kind==Kind.Hall) { display+=Mathf.Min(4,town.Available(Good.Bread)); smokeCount++; }
                if(s.Kind is Kind.Farm or Kind.Windmill or Kind.Bakery)
                    display+=s.ReadyCount+s.Stores[(int)Good.Grain]+s.Stores[(int)Good.Flour];
                if(town.Baking(s) || CookingAtHome(s)) smokeCount++;
            }
            if(active!=display) throw new System.Exception($"Shelf units {active} expected {display}");
            foreach(var walker in walkers)
            {
                var good=walker.Resident.Cargo;
                // Sleeping residents have inactive roots and retain their last pose.
                bool shown=walker.Solid.enabled && walker.Solid.gameObject.activeInHierarchy;
                if(good is not (Good.Grain or Good.Flour or Good.Bread))
                {
                    // A bound sheaf still belongs to the field until the cut finishes.
                    if(shown && !Reaping(walker.Resident) &&
                        (walker.Filter.sharedMesh==SolidLoad(Good.Grain) ||
                         walker.Filter.sharedMesh==SolidLoad(Good.Flour) ||
                         walker.Filter.sharedMesh==SolidLoad(Good.Bread)))
                        throw new System.Exception($"Visible {walker.Filter.sharedMesh.name} during {walker.Resident.Task} at {town.DayTick} without cargo");
                    continue;
                }
                float scale=good==Good.Bread ? .68f : 1;
                if(good==Good.Grain && walker.Food!=null && walker.Food.Lift>0)
                    scale=Mathf.Lerp(1,LandingScale,Mathf.SmoothStep(0,1,walker.Food.Transfer));
                if(walker.Solid.transform.localScale!=Vector3.one*scale)
                    throw new System.Exception("Wrong load size "+good);
                if(!shown || walker.Bundle.enabled || walker.Filter.sharedMesh!=SolidLoad(good))
                    throw new System.Exception("Wrong carried mesh "+good);
            }
            UpdateAtmosphere(0,reduced,false);
            int visible=0;
            foreach(var chimney in chimneys) if(chimney.enabled) visible++;
            if(visible!=(reduced ? 0 : smokeCount))
                throw new System.Exception("Idle or missing smoke");
        }
#endif

        void ShowBread(bool reduced)
        {
            // Update the active batch before counting the waiting goods,
            // regardless of the order the two shelves were constructed.
            foreach(var s in shelves)
                if(s.Work!=null && s.Board && s.Board.gameObject.activeInHierarchy)
                    WorkAtBench(s,reduced);
            int bread=town.Available(Good.Bread);
            for(int i=shelves.Count-1;i>=0;i--)
            {
                var shelf=shelves[i];
                if(!shelf.Board || !shelf.Board.gameObject.activeInHierarchy) { shelves.RemoveAt(i); continue; }
                if(shelf.Counter)
                {
                    bool baking=town.Baking(shelf.Site);
                    if(shelf.Fire.enabled!=baking || !shelf.HeatSet)
                    {
                        shelf.Oven.GetPropertyBlock(props);
                        props.SetFloat("_Baking",baking ? 1 : 0);
                        shelf.Oven.SetPropertyBlock(props);
                        shelf.HeatSet=true;
                        shelf.Fire.enabled=shelf.Coals.enabled=baking;
                    }
                    int batch=shelf.Work.Step==BatchStep.Baking ? OvenCount(shelf.Site) : 0;
                    for(int n=0;n<shelf.Batch.Length;n++) shelf.Batch[n].enabled=n<batch;
                }
                var (good,count)=ShelfContents(shelf,bread);
                if(count==shelf.Count && good==shelf.Good) continue;
                shelf.Count=count;
                shelf.Good=good;
                while(shelf.Pieces.Count<count)
                    shelf.Pieces.Add(Draw("Stock unit",SolidLoad(good),solidSurface,shelf.Board).GetComponent<MeshFilter>());
                for(int n=0;n<shelf.Pieces.Count;n++)
                {
                    var unit=shelf.Pieces[n];
                    unit.gameObject.SetActive(n<count);
                    if(n>=count) continue;
                    var mesh=unit.sharedMesh=SolidLoad(good);
                    float scale=count>=2 && good==Good.Bread ? Mathf.Min(.85f,.88f/count/mesh.bounds.size.x) : 1;
                    if(shelf.Counter) scale=.54f;
                    unit.transform.localScale=Vector3.one*scale;
                    if(shelf.Site.Kind==Kind.Farm)
                    {
                        // Carriers hold the sheaf horizontally. Stand it on the cut stems here.
                        unit.transform.localRotation=Quaternion.Euler(0,0,90);
                        unit.transform.localPosition=new Vector3((n-(count-1)*.5f)*.31f,-mesh.bounds.min.x,0);
                        continue;
                    }
                    unit.transform.localPosition=new Vector3((n-(count-1)*.5f)*(shelf.Counter ? .3f : .92f/count),
                        .352f-mesh.bounds.min.y*scale,0);
                }
            }
        }
    }
}
