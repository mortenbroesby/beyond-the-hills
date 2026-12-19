using System.Collections.Generic;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        AudioSource rowan, birches, brook;
        Material smoke;
        readonly List<MeshRenderer> chimneys = new List<MeshRenderer>();

        public void BeginAtmosphere()
        {
            if (rowan) return;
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
            rowan = Loop("Rowan");
            birches = Loop("Birches");
            brook = Loop("Brook");
            smoke = Keep(new Material(Resources.Load<Shader>("Hearth")));
        }

        public void UpdateAtmosphere(float dt, bool reduced, bool music, bool nature)
        {
            void Mix(AudioSource source, float target)
            {
                if (target > 0 && !source.isPlaying) source.Play();
                source.volume = Mathf.MoveTowards(source.volume,target,dt*(target>0 ? .8f : 4));
                if (source.volume == 0 && source.isPlaying) source.Stop();
            }
            Mix(rowan,music ? 1 : 0);
            Mix(birches,nature ? 1 : 0);
            float distance = Mathf.Abs(Centre.x-8);
            float reach = Mathf.Clamp(Size,3,9);
            Mix(brook,nature ? Mathf.SmoothStep(.74f,0,distance/reach) : 0);

            int count = 0;
            if (!reduced)
            {
                smoke.SetFloat("_Clock",clock);
                foreach (var site in town.Sites)
                {
                    bool hall = site.Kind == Kind.Hall;
                    if ((!hall && site.Kind != Kind.Bakery) || !site.Complete || site.Suspended) continue;
                    if (count == chimneys.Count) chimneys.Add(Draw("Hearth",quad,smoke));
                    var plume = chimneys[count++];
                    plume.enabled = true;
                    // Flue positions measured on the hall and bakery atlas cells.
                    float width = BuildingWidth(site.Kind);
                    var flue = hall ? new Vector3(-.106f,.8f,-.015f) : new Vector3(.255f,.66f,-.015f);
                    plume.transform.rotation = View.transform.rotation;
                    plume.transform.localScale = new Vector3(.32f,.39f,1)*width;
                    plume.transform.position = Ground(site.X,site.Z)
                        + View.transform.rotation * ((flue-Vector3.right*.0896f)*width);
                }
            }
            for (int i=count; i<chimneys.Count; i++) chimneys[i].enabled=false;
        }
    }
}
