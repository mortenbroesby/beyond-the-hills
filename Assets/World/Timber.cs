using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        Mesh log, plank;

        // Extrude each cross section along local X. Separate faces keep the
        // sawn edges crisp and allow a lighter cut surface beneath the bark.
        static Mesh Timber(bool round)
        {
            var points=new List<Vector3>();
            var colors=new List<Color>();
            var indices=new List<int>();
            void Triangle(Vector3 a,Vector3 b,Vector3 c,Color color)
            {
                foreach(var p in new[]{a,b,c})
                {
                    indices.Add(points.Count);
                    points.Add(p);
                    colors.Add(color);
                }
            }
            // Chamfered edges and alternating strips of heartwood on the cut plank.
            int sides=round ? 12 : 16;
            Vector3 Rim(int i)
            {
                float angle=(i%sides+.5f)*2*PI/sides;
                if(round) return new Vector3(0,Cos(angle)*.103f,Sin(angle)*.103f);
                var edge=(i%8) switch {
                    0 => new Vector3(0,.05f,-.09f), 1 => new Vector3(0,.05f,-.032f),
                    2 => new Vector3(0,.05f,-.026f), 3 => new Vector3(0,.05f,.046f),
                    4 => new Vector3(0,.05f,.09f), 5 => new Vector3(0,.04f,.10f),
                    6 => new Vector3(0,.009f,.10f), _ => new Vector3(0,-.04f,.10f)
                };
                return i%16<8 ? edge : -edge;
            }
            var end=Vector3.right*(round ? .33f : .36f);
            var cut=new Color(1,.79f,.49f);
            for(int i=0;i<sides;i++)
            {
                var a=Rim(i);
                var b=Rim(i+1);
                var wood=round ? new Color(.56f,.31f,.16f)*(i%2==0 ? 1 : .86f) : new Color(.95f,.71f,.4f)*(i%8==1 ? .75f : i%2==0 ? 1 : .9f);
                Triangle(a-end,b-end,b+end,wood);
                Triangle(a-end,b+end,a+end,wood);
                Triangle(end,end+a,end+b,cut);
                Triangle(-end,b-end,a-end,cut);
            }
            var mesh=new Mesh {name=round ? "Log" : "Plank"};
            mesh.SetVertices(points);
            mesh.SetColors(colors);
            mesh.SetTriangles(indices,0);
            mesh.RecalculateNormals();
            return mesh;
        }

        internal void VerifyTimber(Good expected, int worker=-1)
        {
            bool found=false;
            foreach(var actor in walkers)
            {
                Good cargo=actor.Resident.Cargo;
                Mesh shape=CarriedMesh(actor.Resident);
                if(actor.Solid.enabled!=(shape!=null) || actor.Bundle.enabled!=(shape==null && cargo!=Good.None)
                    || (shape && (actor.Filter.sharedMesh!=shape || shape.bounds.size.z<=0)))
                    throw new System.Exception("Wrong load for "+actor.Resident.Name);
                if(cargo==expected && (worker<0 || actor.Resident==town.Workers[worker])) found=true;
            }
            if(!found) throw new System.Exception("Missing proof load "+expected);
        }
    }
}
