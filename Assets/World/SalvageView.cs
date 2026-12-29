using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh FreightCrate()
        {
            Crate(0,-.2f,0);
            return Join("Packed tools or ore");
        }

        internal Mesh SalvageStack(int crates,int boards)
        {
            // Leave room at the gate for the person collecting the next load.
            float x=crates>1 ? -.27f : 0;
            float z=boards>0 ? .19f : 0;
            for(int i=0;i<crates;i++) Crate(x+.54f*(i%2),.4f*(i/2),z);
            for(int i=0;i<boards;i++)
            {
                float y=.058f+.112f*i;
                Block(0,y,-.24f,.94f,.11f,.26f,Weather(Heart));
                for(int side=-1;side<=1;side+=2)
                    Block(.31f*side,y,-.24f,.045f,.118f,.27f,Bark);
            }
            return Join("Recovered supplies");
        }
    }

    public sealed partial class ValleyWorld
    {
        readonly List<(Transform root,Kind kind,int stage)> shells=new();
        readonly List<MeshFilter> salvageViews=new();
        readonly Mesh[,] salvageShapes=new Mesh[4,4];

        // Removed buildings no longer have a live site index or workshop props.
        void ShowDismantling()
        {
            for(int i=0;i<town.Dismantling.Count;i++)
            {
                var job=town.Dismantling[i];
                if(i==shells.Count) shells.Add(default);
                var old=shells[i];
                if(old.root)
                {
                    if(old.kind==job.Kind && old.stage==job.Stage && old.root.rotation==FacingRotation(job.Facing) && old.root.position==Ground(job.X,job.Z)) continue;
                    Retire(old.root);
                }
                var root=Structure(job.Kind,job.X,job.Z,job.Stage,job.Facing);
                if(town.Hillside) FitSlope(root,job.Kind,job.X,job.Z,job.Facing,job.Stage,false);
                root.name="Dismantling";
                shells[i]=(root,job.Kind,job.Stage);
            }
            while(shells.Count>town.Dismantling.Count)
            {
                Retire(shells[shells.Count-1].root);
                shells.RemoveAt(shells.Count-1);
            }

            var piles=town.SalvagePiles;
            for(int i=0;i<piles.Count;i++)
            {
                var pile=piles[i];
                int crates=Clamp(pile.Count-pile.Planks,1,3), boards=Clamp(pile.Planks,0,3);
                var mesh=salvageShapes[crates,boards];
                if(!mesh) salvageShapes[crates,boards]=mesh=Keep(new BuildingModel().SalvageStack(crates,boards));
                if(i==salvageViews.Count)
                    salvageViews.Add(Draw("Salvage",mesh,solidSurface).GetComponent<MeshFilter>());
                var view=salvageViews[i];
                if(view.sharedMesh!=mesh) view.sharedMesh=mesh;
                view.transform.position=Ground(pile.X,pile.Z);
            }
            while(salvageViews.Count>piles.Count)
            {
                Retire(salvageViews[salvageViews.Count-1].transform);
                salvageViews.RemoveAt(salvageViews.Count-1);
            }

            void Retire(Transform root)
            {
                root.gameObject.SetActive(false);
                root.name="Cleared";
                Destroy(root.gameObject);
            }
        }
    }
}
