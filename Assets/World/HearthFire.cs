using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        // A single mesh for the whole fire. Each ring wraps around a vertical
        // axis in the firebox. The shader bends the tips without moving the roots.
        static Mesh HearthFire()
        {
            var points=new List<Vector3>();
            var normals=new List<Vector3>();
            var phases=new List<Vector2>();
            var faces=new List<int>();
            void Tongue(float x,float z,float height,float radius,float phase)
            {
                bool spark=phase<0;
                int sides=spark ? 5 : 12, rings=spark ? 2 : 10;
                for(int row=0;row<=rings;row++)
                {
                    float t=(float)row/rings;
                    float width=radius*(spark ? Sin(PI*t) : Pow(1-t,.72f)*(.66f+.56f*Sin(PI*t)));
                    int start=points.Count;
                    for(int i=0;i<sides;i++)
                    {
                        float angle=i*2*PI/sides;
                        var radial=new Vector3(Cos(angle),0,Sin(angle));
                        points.Add(new Vector3(x,height*t,z)+radial*width);
                        normals.Add(radial);
                        phases.Add(new Vector2(t,phase));
                        if(row==rings) continue;
                        int a=start+i,b=start+(i+1)%sides;
                        faces.Add(a); faces.Add(a+sides); faces.Add(b);
                        faces.Add(b); faces.Add(a+sides); faces.Add(b+sides);
                    }
                }
            }

            // Taller flames behind the front log, shorter ones licking over its rim.
            Tongue(-.245f,.039f,.346f,.108f,.4f);
            Tongue(.016f,.056f,.435f,.134f,2.4f);
            Tongue(.236f,.024f,.326f,.098f,4.7f);
            Tongue(-.111f,-.008f,.371f,.086f,5.6f);
            Tongue(.129f,-.026f,.306f,.092f,1.3f);
            Tongue(-.197f,-.072f,.208f,.051f,3.8f);
            Tongue(.052f,-.081f,.244f,.064f,6.8f);
            for(int i=0;i<4;i++) Tongue(-.27f+.17f*i,-.063f,.032f,.009f,-1-i);

            var mesh=new Mesh { name="Hall flame tongues and embers" };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0,phases);
            mesh.SetTriangles(faces,0);
            mesh.bounds=new Bounds(new Vector3(0,.25f,0),new Vector3(.94f,.57f,.44f));
            return mesh;
        }

        void ExtinguishHearth()
        {
            if(!hallFire || !hallFire.gameObject.activeSelf) return;
            hallFire.gameObject.SetActive(false);
            hearthWall.SetPropertyBlock(null);
            boards.SetFloat("_Embers",0);
        }

        void LightHearth()
        {
            if(!hallFire.gameObject.activeSelf) hallFire.gameObject.SetActive(true);
            float time=clock/SimulationClock.ClockRate;
            hallFire.sharedMaterial.SetFloat("_Clock",time);
            float light=1+.09f*Sin(time*5.7f)+.05f*Sin(time*11.3f+.65f);
            boards.SetFloat("_Embers",light);
            hearthLight.SetFloat("_Embers",light);
            hearthWall.SetPropertyBlock(hearthLight);
        }
    }
}
