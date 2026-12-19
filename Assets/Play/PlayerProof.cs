using UnityEngine;
using System.IO;
using System;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool proof;
#if UNITY_STANDALONE_OSX
        string folder;
        int frame;
        void StartProofIfRequested()
        {
            var args=Environment.GetCommandLineArgs();
            int i=Array.IndexOf(args,"-valleyProof");
            if(i<0 || i+1>=args.Length) return;
            folder=args[i+1];
            Directory.CreateDirectory(folder);
            proof=true;
            Application.runInBackground=true;
            ValleySave.Prefix="proof.";
            PlayerPrefs.DeleteKey("proof.0");
            PlayerPrefs.DeleteKey("proof.1");
        }
        void Shot(string name) => ScreenCapture.CaptureScreenshot(Path.Combine(folder,name+".png"));
        void ProofStep()
        {
            try
            {
                switch(++frame)
                {
                    case 8: Shot("Title"); break;
                    case 12: StartValley(); break;
                    case 18:
                        foreach(float span in new[]{2.4f,7.5f,16f})
                        {
                            world.Size=span;
                            var origin=world.Ground(0,0);
                            var a=world.View.WorldToScreenPoint(origin);
                            var u=world.View.WorldToScreenPoint(origin+Vector3.right)-a;
                            var v=world.View.WorldToScreenPoint(origin-Vector3.forward)-a;
                            float angle=Mathf.Atan2(u.y,u.x)*Mathf.Rad2Deg;
                            var slope=world.Ground(5,-3);
                            var pick=world.GroundAt(world.View.WorldToScreenPoint(slope));
                            if(Mathf.Abs(angle-30)>.01f || Mathf.Abs(u.y+v.y)>.01f || Mathf.Abs(u.x-v.x)>.01f ||
                                Vector2.Distance(pick,new Vector2(5,-3))>.01f) throw new Exception("Projection");
                            Debug.Log($"VALLEY projection {span} {angle} {pick}");
                        }
                        world.Size=zoom;
                        Shot("Opening"); break;
                    case 19: Open(Panel.Construct); Shot("Build"); break;
                    case 22:
                        void Build(Kind kind,int x,int z)
                        {
                            PlaceMode(kind);
                            Pick(world.View.WorldToScreenPoint(world.Ground(x,z)));
                            ConfirmTool();
                            if(site<0 || town.Sites[site].Kind!=kind) throw new Exception("Pick "+kind);
                        }
                        Build(Kind.Woodcutter,-7,4); Build(Kind.Sawmill,-4,-1);
                        Build(Kind.Quarry,-9,-5); Build(Kind.Farm,0,-5);
                        Build(Kind.Bakery,5,4); Build(Kind.Windmill,5,-4);
                        Advance(.5f);
                        if(town.Carried(Good.Plank)==0 || !Save() || saved==null) throw new Exception("save");
                        StartValley(saved);
                        if(town.Carried(Good.Plank)==0) throw new Exception("cargo");
                        break;
                    case 26:
                        toast="";
                        if(ReferenceEquals(saved.Town,town) || saved.Seconds>=age) throw new Exception("shared checkpoint");
                        float previous=saved.Seconds;
                        if(!Save()) throw new Exception("second checkpoint");
                        int latest=PlayerPrefs.GetInt(ValleySave.Prefix+"head");
                        PlayerPrefs.SetString(ValleySave.Prefix+latest,"{}");
                        var recovered=ValleySave.Load();
                        if(recovered==null || recovered.Seconds!=previous) throw new Exception("backup checkpoint");
                        break;
                    case 29: Shot("Construction"); break;
                    case 36:
                        Advance(98);
                        zoom=8.7f; world.Focus(-2,-1);
                        break;
                    case 44: Shot("Settlement"); break;
                    case 48: zoom=3.8f; world.Focus(-4,-1); break;
                    case 57: Shot("Mill"); break;
                    case 62: Advance(200); if(!town.Depart(false)) throw new Exception("bread"); Advance(6); break;
                    case 72: toast=""; Shot("Guardian"); break;
                    case 77:
                        paused=false;
                        for(int i=0;i<400 && !town.Passage;i++)
                        {
                            if(town.BlowIn<.65f) town.Dodge(); else town.Strike();
                            town.Tick(.05f);
                        }
                        Advance(18);
                        town.ReturnHome(); Advance(25);
                        town.BakeBiscuits=true; Advance(150);
                        if(!town.DepartFar()) throw new Exception("recipe");
                        Advance(32); break;
                    case 88: Shot("Lookout"); break;
                    case 95:
                        if(!town.Lookout) throw new Exception("lookout");
                        Debug.Log("VALLEY PASS "+age); Application.Quit(); break;
                }
                if(playing) Advance(.05f);
            }
            catch(Exception e) { Debug.LogException(e); Application.Quit(1); }
        }
#else
        void StartProofIfRequested() { proof=false; }
        void ProofStep() {}
#endif
    }
}
