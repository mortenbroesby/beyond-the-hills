using System.Collections.Generic;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        AudioSource birches, brook;
        Material smoke;
        readonly List<MeshRenderer> breath=new();

        bool CookingAtHome(Site home) => town.OpenMeadow && town.Hour>=17 && town.Hour<23 &&
            !home.Suspended && home.Occupants>0 && home.Kind is Kind.Cottage or Kind.FamilyCottage;
        readonly List<MeshRenderer> chimneys = new List<MeshRenderer>();

        public void BeginAtmosphere()
        {
            if (birches) return;
            AudioSource Loop(string name)
            {
                var source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = true;
                source.spatialBlend = 0;
                source.volume = 0;
                source.clip = Resources.Load<AudioClip>(name);
                return source;
            }
            birches = Loop("Birches");
            brook = Loop("Brook");
            smoke = Keep(new Material(Resources.Load<Shader>("Hearth")));
        }

        public void UpdateAtmosphere(float dt, bool reduced, bool nature)
        {
            void Mix(AudioSource source, float target)
            {
                if (target > 0 && !source.isPlaying) source.Play();
                source.volume = Mathf.MoveTowards(source.volume,target,dt*(target>0 ? .8f : 4));
                if (source.volume == 0 && source.isPlaying) source.Stop();
            }
            Mix(birches,nature ? 1 : 0);
            float distance = Mathf.Max(0,Mathf.Abs(Centre.x-town.RiverX(Mathf.RoundToInt(Centre.y)))-town.HalfWidth(Mathf.RoundToInt(Centre.y)));
            float reach = Mathf.Clamp(Size,3,9);
            Mix(brook,nature ? Mathf.SmoothStep(.74f,0,distance/reach) : 0);

            int visible=0;
            if(!reduced && Lit(ValleyLight.Weather) && town.CurrentSeason==Season.Winter && Size<6 && View.enabled)
                foreach(var actor in walkers)
                {
                    if(!actor.Root.gameObject.activeSelf || actor.Resident.Task==Work.Sleeping) continue;
                    float pulse=Mathf.Repeat(clock*.49f+actor.Resident.Face*.37f,1);
                    if(pulse>.55f) continue;
                    if(visible==breath.Count) breath.Add(Draw("Breath",quad,smoke));
                    var puff=breath[visible++];
                    puff.enabled=true;
                    puff.transform.rotation=View.transform.rotation;
                    puff.transform.localScale=new Vector3(.20f,.24f,1)*(1+pulse);
                    puff.transform.position=actor.Root.position+Vector3.up*(.83f+pulse*.26f)
                        +actor.Heading*(.12f+.21f*pulse)-View.transform.right*.06f;
                }
            for(int i=visible;i<breath.Count;i++) breath[i].enabled=false;
            int count = 0;
            if (!reduced)
            {
                smoke.SetFloat("_Clock",clock);
                foreach (var site in town.Sites)
                {
                    bool hall = site.Kind == Kind.Hall;
                    if(!site.Complete || site.Suspended) continue;
                    bool furnace=Town.Furnace(site.Kind);
                    if(furnace)
                    {
                        if(!town.Firing(site)) continue;
                    }
                    else if(!hall && !CookingAtHome(site) && !town.Baking(site)) continue;
                    if (count == chimneys.Count) chimneys.Add(Draw("Hearth",quad,smoke));
                    var plume = chimneys[count++];
                    plume.enabled = true;
                    float width = BuildingWidth(site.Kind);
                    var flue = CookingAtHome(site) ?
                        (site.Kind==Kind.Cottage ? new Vector3(-.66f,2.22f,.96f) : new Vector3(-.39f,2.9f,1.96f)) :
                        hall ? BuildingModel.Flue : furnace ? BuildingModel.MetalFlue(site.Kind) : BuildingModel.OvenFlue;
                    plume.transform.rotation = View.transform.rotation;
                    plume.transform.localScale = new Vector3(.32f,.39f,1)*width;
                    plume.transform.position = Ground(site.X,site.Z)
                        + FacingRotation(site.Facing)*flue - View.transform.right*(.0896f*width);
                }
            }
            for (int i=count; i<chimneys.Count; i++) chimneys[i].enabled=false;
        }
    }
}
