using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    [System.Flags]
    public enum ValleyLight
    {
        Original=0, Depth=1, Sun=2, Air=4, Lamps=8, Weather=16, Finish=32,
        All=Depth|Sun|Air|Lamps|Weather|Finish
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
        int lightCount=-1,siteCount=-1;
        bool lastBlackout;

        // A world-space footprint map keeps shader cost independent of the number of lamps.
        // Red absorbs ambient light, green emits it, blue marks woodland and alpha catches reflections.
        void Stamp(float x,float z,float radius,float shade,float glow,float trees=0,float reflection=0)
        {
            float u=(x-fieldCentre.x)*Density+FieldSize*.5f-.5f;
            float v=(z-fieldCentre.y)*Density+FieldSize*.5f-.5f;
            float r=radius*Density;
            if(u<-r || v<-r || u>FieldSize+r || v>FieldSize+r) return;
            int left=Max(0,FloorToInt(u-r)),right=Min(FieldSize-1,CeilToInt(u+r));
            int top=Max(0,FloorToInt(v-r)),bottom=Min(FieldSize-1,CeilToInt(v+r));
            for(int j=top;j<=bottom;j++)
            for(int i=left;i<=right;i++)
            {
                float a=1-((u-i)*(u-i)+(v-j)*(v-j))/(r*r);
                if(a<=0) continue;
                a*=a*255;
                ref var pixel=ref lightPixels[j*FieldSize+i];
                pixel.r=(byte)Max(pixel.r,shade*a);
                pixel.g=(byte)Max(pixel.g,glow*a);
                pixel.b=(byte)Max(pixel.b,trees*a);
                pixel.a=(byte)Max(pixel.a,reflection*a);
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
            if(!force && clock<nextField && siteCount==town.Sites.Count && lastBlackout==town.Blackout &&
                lightCount==town.LightsOn && (Centre-fieldCentre).sqrMagnitude<16) return;
            nextField=clock+.35f;
            siteCount=town.Sites.Count;
            lastBlackout=town.Blackout;
            lightCount=town.LightsOn;
            fieldCentre=new Vector2(Round(Centre.x),Round(Centre.y));
            System.Array.Clear(lightPixels,0,lightPixels.Length);
            foreach(var (root,area,tree) in groves)
            {
                if(!tree || !root.gameObject.activeSelf) continue;
                int x=Town.Parent(area.GX),z=Town.Parent(area.GZ);
                if(Abs(x-fieldCentre.x)>35 || Abs(z-fieldCentre.y)>35 || !town.Known(x,z)) continue;
                Stamp(x,z,2.1f,.68f,0,1);
            }
            foreach(var tree in town.Trees)
                Stamp(Town.FineCentre(tree.GX),Town.FineCentre(tree.GZ),1.25f,.76f,0,1);
            foreach(var plot in town.Plots)
                if(plot.Kind is PlotKind.Fence or PlotKind.Stone)
                    Stamp(Town.FineCentre(plot.GX),Town.FineCentre(plot.GZ),.52f,.94f,0);
            foreach(var site in town.Sites)
            {
                if(!town.Known(site.X,site.Z)) continue;
                float width=BuildingWidth(site.Kind);
                Stamp(site.X,site.Z,width*.74f,site.Complete ? 1 : .45f,0);
                if(!site.Complete) continue;
                bool wired=town.District && site.Kind==Kind.FamilyCottage;
                bool hearth=Town.Furnace(site.Kind) && town.Firing(site) || town.Baking(site);
                if(wired ? !town.LampLit(site.X,site.Z) : !site.IsHome && site.Kind!=Kind.Hall && !hearth) continue;
                float glow=hearth ? 1 : .8f;
                Stamp(site.X,site.Z,width,0,glow);
                Stamp(site.X,site.Z,width*2.35f,0,0,0,glow);
                Stamp(site.GateX,site.GateZ,1.9f,0,glow);
            }
            if(town.District)
                foreach(var post in town.Poles)
                    if(town.LampLit(post.X,post.Z) && town.Known(post.X,post.Z))
                    {
                        Stamp(post.X,post.Z+.47f,2.45f,0,1);
                        Stamp(post.X,post.Z,5,0,0,0,.84f);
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
                    mat.SetVector("_Climate",Vector4.zero);
                    mat.SetVector("_LightBounds",Vector4.zero);
                }
                weatherSurface.SetVector("_Climate",Vector4.zero);
                if(airLayer) airLayer.enabled=false;
                if(lens) lens.enabled=false;
                return;
            }
            bool rain=town.WeatherToday==Weather.Rain;
            float wet=rain ? 1 : town.WeatherYesterday==Weather.Rain ?
                Clamp01(1-town.DayTick/(Town.DaySeconds*5f)) : 0;
            float progress=InverseLerp(rise,set,hour);
            float east=Cos(progress*PI);
            float low=Abs(east);
            float night=day.x;
            float motion=reduced ? 0 : clock;
            if(Lit(ValleyLight.Sun))
            {
                sun.x=.22f+.4f*low;
                sun.y=.34f+.46f*low;
                sun.z=(.31f-.14f*day.w)*(1-.83f*night);
            }
            var effects=new Vector4(Lit(ValleyLight.Depth)?1:0,Lit(ValleyLight.Sun)?1:0,
                Lit(ValleyLight.Air)?1:0,Lit(ValleyLight.Lamps)?1:0);
            var climate=new Vector4(Lit(ValleyLight.Weather)?1:0,Lit(ValleyLight.Finish)?1:0,wet,reduced ? 0 : 1);
            var sky=new Vector4(east,.52f-.24f*low,motion,Size);
            // Refresh even with a stationary reduced-motion clock when the grid changes.
            LightField(changed || reduced && town.DayTick/10!=fieldTick/10);
            fieldTick=town.DayTick;
            var bounds=new Vector4(fieldCentre.x,fieldCentre.y,Density/FieldSize,1);
            void Bind(Material mat)
            {
                mat.SetVector("_Passes",effects);
                mat.SetVector("_Climate",climate);
                mat.SetVector("_SkyArc",sky);
                mat.SetVector("_LightBounds",bounds);
                mat.SetTexture("_LightField",lightMap);
            }
            foreach(var mat in outdoors) Bind(mat);
            weatherSurface.SetVector("_Climate",climate);
            bool aurora=effects.w>0 && town.CurrentSeason==Season.Winter && town.Day%3==0 && day.w==0 && night>0;
            bool showAir=aurora || effects.z>0 || climate.x>0 && !reduced && day.w==0;
            if(!airLayer && showAir)
            {
                air=Keep(new Material(Resources.Load<Shader>("Air")) {renderQueue=3980});
                air.mainTexture=knowledge;
                airLayer=Draw("Valley air",relief,air);
            }
            if(airLayer)
            {
                airLayer.enabled=showAir;
                Bind(air);
                air.SetVector("_Origin",fog.GetVector("_Origin"));
                air.SetVector("_Daylight",day);
                air.SetVector("_Seasons",terrain.GetVector("_Seasons"));
                air.SetFloat("_Aurora",aurora ? night : 0);
            }
            if(!lens && (effects.w+climate.y)>0)
            {
                lens=View.gameObject.AddComponent<ValleyLens>();
                lens.Filter=Keep(new Material(Resources.Load<Shader>("ValleyLens")));
            }
            if(lens)
            {
                lens.enabled=effects.w>0 || climate.y>0 && (Size>8 || !reduced && emerge>0);
                lens.Filter.SetVector("_Optics",new Vector4(effects.w,climate.y*InverseLerp(8,19,Size),
                    reduced ? 0 : emerge*climate.y,night));
            }
        }
        int fieldTick;
    }
}
