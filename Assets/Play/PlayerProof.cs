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
                        foreach(float span in new[]{2.4f,7.5f,16f,24f})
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
                        int active=PlayerPrefs.GetInt(ValleySave.Prefix+"head");
                        string key=ValleySave.Prefix+active;
                        string current=PlayerPrefs.GetString(key);
                        PlayerPrefs.SetString(key,current.Replace(saved.Build,"other-build"));
                        if(ValleySave.Load()!=null) throw new Exception("Accepted a different build's save");
                        PlayerPrefs.SetString(key,current);
                        Debug.Log("VALLEY rejected foreign build and restored current save");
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
                    case 57:
                        foreach(float span in new[]{2.4f,7.5f,16f,24f}) { world.Size=span; world.VerifyFoundations(); }
                        world.Size=zoom; Shot("Mill"); break;
                    case 62:
                        Advance(160);
                        if(!town.Recipe || town.Available(Good.Bread)<4) throw new Exception("bread");
                        town.BakeBiscuits=true;
                        Advance(150);
                        if(town.Available(Good.Biscuit)<1) throw new Exception("bakery");
                        if(!town.BuildRoad(0,1,5,1)) throw new Exception("road");
                        Centre(); toast="";
                        break;
                    case 74: Shot("Road"); break;
                    case 76:
                        if(!town.Place(Kind.Farm,18,-6) || !town.Place(Kind.Woodcutter,-17,10)) throw new Exception("expansion");
                        Advance(160);
                        zoom=21; world.Focus(0,0);
                        break;
                    case 88: Shot("Valley"); break;
                    case 94:
                        if(!town.Sites[7].Complete || !town.Sites[8].Complete) throw new Exception("distant delivery");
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
