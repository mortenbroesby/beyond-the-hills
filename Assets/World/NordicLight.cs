using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    [System.Flags]
    public enum ValleyLight
    {
        // Stored preference bits. Do not reuse the retired values 4 and 16.
        Original=0, Depth=1, Sun=2, Lamps=8, Finish=32,
        All=Depth|Sun|Lamps|Finish
    }

    public sealed partial class ValleyWorld
    {
        public ValleyLight Lighting { get; set; }
        ValleyLight applied;
        bool Lit(ValleyLight pass) => (Lighting & pass)!=0;
        Material air;
        MeshRenderer airLayer;
        ValleyLens lens;
        float emerge;
        const int FieldSize=192;
        const float Density=3;
        Texture2D lightMap;
        Color32[] lightPixels;
        Vector2 fieldCentre;
        float nextField;
        int lightCount=-1,siteCount=-1,machineCount=-1;
        bool lastBlackout;

        // A world-space footprint map keeps shader cost independent of the number of lamps.
        // Red absorbs ambient light, green emits it, blue marks crowns and alpha catches reflections.
        void Stamp(float x,float z,float radius,float shade,float glow,float reflection=0,float halfX=0,float halfZ=0,bool crown=false)
        {
            float u=(x-fieldCentre.x)*Density+FieldSize*.5f-.5f;
            float v=(z-fieldCentre.y)*Density+FieldSize*.5f-.5f;
            float r=radius*Density;
            halfX*=Density;
            halfZ*=Density;
            float rx=r+halfX,rz=r+halfZ;
            if(u<-rx || v<-rz || u>FieldSize+rx || v>FieldSize+rz) return;
            int left=Max(0,FloorToInt(u-rx)),right=Min(FieldSize-1,CeilToInt(u+rx));
            int top=Max(0,FloorToInt(v-rz)),bottom=Min(FieldSize-1,CeilToInt(v+rz));
            // Distance to a point for lamps and trees, to the nearest wall for foundations.
            // Share the vertical distance across a row. Each stamp affects only
            // a subset of channels, so leave the rest of the footprint untouched.
            float radiusSquared=r*r;
            for(int j=top;j<=bottom;j++)
            {
                float dz=Max(0,Abs(v-j)-halfZ);
                float rowSquared=dz*dz;
                if(rowSquared>=radiusSquared) continue;
                int row=j*FieldSize;
                for(int i=left;i<=right;i++)
                {
                    float dx=Max(0,Abs(u-i)-halfX);
                    float a=1-(dx*dx+rowSquared)/radiusSquared;
                    if(a<=0) continue;
                    a*=a*255;
                    ref var pixel=ref lightPixels[row+i];
                    if(shade>0 && shade*a>pixel.r) pixel.r=(byte)(shade*a);
                    if(glow>0 && glow*a>pixel.g) pixel.g=(byte)(glow*a);
                    if(crown && a>pixel.b) pixel.b=(byte)a;
                    if(reflection>0 && reflection*a>pixel.a) pixel.a=(byte)(reflection*a);
                }
            }
        }

        void LightField(bool force)
        {
            if(!lightMap)
            {
                lightMap=Keep(new Texture2D(FieldSize,FieldSize,TextureFormat.RGBA32,false,true)
                    {name="Valley light",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear});
                lightPixels=new Color32[FieldSize*FieldSize];
            }
            if(!force && clock<nextField && siteCount==town.Sites.Count && machineCount==town.Machines.Count && lastBlackout==town.Blackout &&
                lightCount==town.LightsOn && (Centre-fieldCentre).sqrMagnitude<16) return;
            nextField=clock+.35f;
            siteCount=town.Sites.Count;
            machineCount=town.Machines.Count;
            lastBlackout=town.Blackout;
            lightCount=town.LightsOn;
            fieldCentre=new Vector2(Round(Centre.x),Round(Centre.y));
            System.Array.Clear(lightPixels,0,lightPixels.Length);
            foreach(var (root,area,tree) in groves)
            {
                if(!tree || !root.gameObject.activeSelf) continue;
                int x=Town.Parent(area.GX),z=Town.Parent(area.GZ);
                if(Abs(x-fieldCentre.x)>35 || Abs(z-fieldCentre.y)>35 || !town.Known(x,z)) continue;
                Stamp(root.position.x,-root.position.z,1.63f,town.Hillside ? .49f : .9f,0,crown:true);
            }
            foreach(var tree in town.Trees)
                Stamp(Town.FineCentre(tree.GX),Town.FineCentre(tree.GZ),1.38f,.9f,0,crown:tree.Ripe);
            foreach(var plot in town.Plots)
                if(plot.Kind is PlotKind.Fence or PlotKind.Stone)
                    Stamp(Town.FineCentre(plot.GX),Town.FineCentre(plot.GZ),.52f,.94f,0);
            foreach(var site in town.Sites)
            {
                if(!town.Known(site.X,site.Z)) continue;
                float width=BuildingWidth(site.Kind);
                var body=Town.Body(site.X,site.Z,site.Facing,site.Kind);
                Stamp(body.CentreX,body.CentreZ,.98f,site.Complete ? .92f : .45f,0,
                    halfX:body.Width*.5f/Town.Subdivisions-.18f,halfZ:body.Height*.5f/Town.Subdivisions-.18f);
                if(!site.Complete) continue;
                bool wired=town.District && site.Kind==Kind.FamilyCottage;
                bool hearth=Town.Furnace(site.Kind) && town.Firing(site) || town.Baking(site);
                if(wired ? !town.LampLit(site.X,site.Z) : !site.IsHome && site.Kind!=Kind.Hall && !hearth) continue;
                float glow=hearth ? 1 : .85f;
                Stamp(body.CentreX,body.CentreZ,width*1.14f,0,glow*.78f);
                Stamp(site.X,site.Z,width*2.35f,0,0,glow);
                // Extend the lit threshold along the lane, including rotated and longer homes.
                int dx=System.Math.Sign(site.GateX-site.X),dz=System.Math.Sign(site.GateZ-site.Z);
                Stamp(site.GateX+.48f*dx,site.GateZ+.48f*dz,1.53f,0,glow,
                    halfX:.53f*Abs(dx),halfZ:.53f*Abs(dz));
            }
            foreach(var m in town.Machines)
            {
                if(m.Kind is not (Machine.Boiler or Machine.Engine or Machine.Dynamo) || !town.Known(m.X,m.Z)) continue;
                Stamp(m.X+.5f,m.Z+.5f,.87f,.88f,0,halfX:.73f,halfZ:.61f);
                if(m.Kind==Machine.Boiler && town.MachinePowered(m)) Stamp(m.X+.62f,m.Z+1.23f,1.22f,0,.87f);
            }
            if(town.BonfireOpen && town.Hour>=17 && town.Hour<23 && town.Known(town.BonfireX,town.BonfireZ))
                Stamp(town.BonfireX,town.BonfireZ,3.15f,0,1);
            if(town.District)
                foreach(var post in town.Poles)
                    if(town.LampLit(post.X,post.Z) && town.Known(post.X,post.Z))
                    {
                        Stamp(post.X,post.Z+.47f,2.85f,0,1);
                        Stamp(post.X,post.Z,5,0,0,.84f);
                    }
            lightMap.SetPixels32(lightPixels);
            lightMap.Apply(false,false);
        }

        void NordicSky(float hour,float rise,float set,Vector4 day,bool reduced,ref Vector4 sun)
        {
            if(Lighting==ValleyLight.Original && applied==Lighting) return;
            bool changed=applied!=Lighting;
            applied=Lighting;
            if(changed && Lighting==ValleyLight.Original)
            {
                foreach(var mat in outdoors)
                {
                    mat.SetVector("_Passes",Vector4.zero);
                    mat.SetVector("_LightBounds",Vector4.zero);
                }
                if(airLayer) airLayer.enabled=false;
                if(lens) lens.enabled=false;
                return;
            }
            float progress=InverseLerp(rise,set,hour);
            float east=Cos(progress*PI);
            float low=Abs(east);
            float night=day.x;
            float motion=reduced ? 0 : clock;
            if(Lit(ValleyLight.Sun))
            {
                sun.x=.22f+.4f*low;
                sun.y=.34f+.89f*low*low;
                sun.z=(.34f+.14f*low)*(1-.61f*day.w)*(1-.91f*night);
            }
            var effects=new Vector4(Lit(ValleyLight.Depth)?1:0,Lit(ValleyLight.Sun)?1:0,
                Lit(ValleyLight.Finish)?1:0,Lit(ValleyLight.Lamps)?1:0);
            var sky=new Vector4(east,.52f-.24f*low,motion,Size);
            // Refresh even with a stationary reduced-motion clock when the grid changes.
            LightField(changed || reduced && town.DayTick/10!=fieldTick/10);
            fieldTick=town.DayTick;
            var bounds=new Vector4(fieldCentre.x,fieldCentre.y,Density/FieldSize,1);
            void Bind(Material mat)
            {
                mat.SetVector("_Passes",effects);
                mat.SetVector("_SkyArc",sky);
                mat.SetVector("_LightBounds",bounds);
                mat.SetTexture("_LightField",lightMap);
            }
            foreach(var mat in outdoors) Bind(mat);
            bool aurora=effects.w>0 && town.CurrentSeason==Season.Winter && town.Day%3==0 && day.w==0 && night>0;
            if(!airLayer && aurora)
            {
                air=Keep(new Material(Resources.Load<Shader>("Air")) {renderQueue=3980});
                air.mainTexture=knowledge;
                airLayer=Draw("Valley air",relief,air);
            }
            if(airLayer) airLayer.enabled=aurora;
            if(aurora)
            {
                air.SetVector("_SkyArc",sky);
                air.SetVector("_Origin",fog.GetVector("_Origin"));
                air.SetFloat("_Aurora",night);
            }
            if(!lens && (effects.w+effects.z)>0)
            {
                lens=View.gameObject.AddComponent<ValleyLens>();
                lens.Filter=Keep(new Material(Resources.Load<Shader>("ValleyLens")));
            }
            if(lens)
            {
                lens.enabled=effects.w>0 || effects.z>0 && (Size>8 || !reduced && emerge>0);
                lens.Filter.SetVector("_Optics",new Vector4(effects.w,effects.z*InverseLerp(8,19,Size),
                    reduced ? 0 : emerge*effects.z,night));
            }
        }
        int fieldTick;
    }
}
