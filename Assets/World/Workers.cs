using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        sealed class Walker
        {
            public Transform Root;
            public MeshRenderer Body,Bundle;
            public Vector2 Previous;
            public float Distance;
            public int Pose=1;
            public bool Rear,Flip;
        }
        readonly List<Walker> walkers=new List<Walker>();
        Transform hero,guardian;
        static readonly Vector2[,] TowardFeet = {
            { new Vector2(198,351), new Vector2(178,341), new Vector2(154,356), new Vector2(133,341) },
            { new Vector2(198,357), new Vector2(178,339), new Vector2(154,357), new Vector2(133,341) },
            { new Vector2(198,346), new Vector2(178,336), new Vector2(154,346), new Vector2(133,330) }
        };
        static readonly Vector2[,] AwayFeet = {
            { new Vector2(213,344), new Vector2(185,340), new Vector2(158,347), new Vector2(140,342) },
            { new Vector2(213,340), new Vector2(185,337), new Vector2(158,344), new Vector2(140,337) },
            { new Vector2(213,342), new Vector2(185,338), new Vector2(158,344), new Vector2(140,338) }
        };

        Transform Figure(string key,float width,float x,float z)
        {
            var root=Root(key,x,z);
            var tex=sheets[key];
            var r=Draw(key,quad,paint,root);
            Frame(r,key,new Rect(0,0,tex.width,tex.height),width,new Vector2(.5f,.036f));
            Shadow(root,width*.27f);
            return root;
        }

        void Figures()
        {
            hero=Figure("Hero",.93f,town.HeroX,town.HeroZ);
            guardian=Figure("Guardian",1.76f,8,0);
            guardian.position+=Vector3.up*.116f;
            foreach (var w in town.Workers)
            {
                var root=Root(w.Name,w.X,w.Z);
                walkers.Add(new Walker {
                    Root=root, Previous=new Vector2(w.X,w.Z),
                    Body=Draw("Walk",quad,paint,root),
                    Bundle=Draw("Bundle",quad,paint,root)
                });
                Shadow(root,.31f);
            }
        }

        public Vector2 WorkerPoint(int index) =>
            View.WorldToScreenPoint(walkers[index].Root.position+View.transform.up*.43f);

        void Animate()
        {
            hero.position=Ground(town.HeroX,town.HeroZ)+(Abs(town.HeroX-8)<1.55f && Abs(town.HeroZ)<.7f ? .12f : 0)*Vector3.up;
            guardian.gameObject.SetActive(!town.Passage);
            for (int i=0;i<walkers.Count;i++)
            {
                var w=town.Workers[i];
                var actor=walkers[i];
                var pos=new Vector2(w.X,w.Z);
                var motion=pos-actor.Previous;
                actor.Previous=pos;
                if (motion.sqrMagnitude>.000001f)
                {
                    actor.Rear=motion.x>motion.y;
                    actor.Flip=motion.x+motion.y<0;
                    actor.Distance=Repeat(actor.Distance+motion.magnitude,1.12f);
                    actor.Pose=FloorToInt(actor.Distance/.28f);
                }
                if (w.Task==Work.Idle || w.Task==Work.Processing)
                {
                    actor.Pose=1;
                    if (w.Task==Work.Idle) { actor.Rear=false; actor.Flip=i%4>=2; }
                }

                // Separate the crew at the common gate. Fade the offsets while
                // leaving the yard so stride and facing still use the real route.
                float yard=1-SmoothStep(0,1,Vector2.Distance(pos,Vector2.up)/1.35f);
                float right=(i%4-1.5f)*1.08f+(i/4)*.43f-.71f;
                float near=.79f+(i/4)*1.68f+Sin(i*3.4f)*.51f;
                pos+=yard*new Vector2(right-near,right+near)*.7071f;
                actor.Root.position=Ground(pos.x,pos.y);

                int row=w.Cargo==Good.Log ? 1 : w.Cargo==Good.Plank ? 2 : 0;
                var foot=(actor.Rear ? AwayFeet : TowardFeet)[row,actor.Pose];
                var rect=new Rect(actor.Pose*362,row*362,362,362);
                var pivot=new Vector2(foot.x/362,1-foot.y/362);
                Frame(actor.Body,actor.Rear ? "MartaAway" : "MartaToward",rect,
                    (actor.Rear ? 1.04f : .99f)*(1+(i%3-1)*.05f),pivot,actor.Flip,i);
                actor.Bundle.enabled=row==0 && w.Cargo!=Good.None;
                if (actor.Bundle.enabled)
                {
                    var pack=actor.Bundle;
                    Frame(pack,"Harvest",HarvestCell((int)w.Cargo-1),.43f,new Vector2(.5f,.5f));
                    pack.transform.localPosition+=View.transform.rotation*new Vector3(actor.Flip ? -.21f : .21f,.4f,-.05f);
                }
            }
        }
    }
}
