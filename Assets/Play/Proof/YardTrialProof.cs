#if VALLEY_PROOF
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        readonly Dictionary<(Kind,int,bool),Mesh> trialYards=new();
        readonly Dictionary<(int,bool,int),Mesh> washing=new();

        void HangWashing(Transform frame,Site site,(int colour,bool shared) style)
        {
            // The address stays fixed when the household changes or the weather clears.
            int layout=((site.X-site.Z)%3+3)%3;
            var key=(style.colour,style.shared,layout);
            if(!washing.TryGetValue(key,out var cloth))
            {
                cloth=Keep(new BuildingModel().TrialWashing(style.colour-1,style.shared,layout));
                CheckYardBounds(cloth,site.Kind);
                washing.Add(key,cloth);
            }
            var part=Draw("Washing",cloth,solidSurface,frame);
            frame.GetComponent<MeshRenderer>().GetPropertyBlock(props);
            part.SetPropertyBlock(props);
        }

        internal Mesh HangingCloth(int index)
        {
            var part=houses[index].Find("Structure/Washing");
            return part && part.gameObject.activeInHierarchy ? part.GetComponent<MeshFilter>().sharedMesh : null;
        }

        static void CheckYardBounds(Mesh mesh,Kind kind)
        {
            var points=mesh.vertices;
            for(int facing=0;facing<4;facing++)
            {
                var body=Town.Body(0,0,facing,kind);
                var turn=FacingRotation(facing);
                foreach(var vertex in points)
                {
                    var p=turn*vertex;
                    if(Mathf.Abs(p.x-body.CentreX)>.5f*body.Width/Town.Subdivisions ||
                        Mathf.Abs(-p.z-body.CentreZ)>.5f*body.Height/Town.Subdivisions)
                        throw new Exception($"Outside {kind} body at {facing} {p}");
                }
            }
        }

        internal Mesh RefreshTrialYard(int index)
        {
            var site=town.Sites[index];
            var style=HouseholdStyle(site);
            var frame=houses[index].Find("Structure");
            var child=frame.Find("Yard trial");
            bool saw=site.Kind==Kind.Sawmill;
            // Leave the covered side free where the ground rises above the sill.
            bool banked=false;
            if(!saw)
                for(int i=0;i<=12;i++)
                    for(int side=-1;side<=1;side+=2)
                    {
                        if(site.Kind==Kind.Cottage && side>0) continue;
                        var p=frame.TransformPoint(side*1.45f,.13f,i*.1f-.3f);
                        banked|=Height(p.x,-p.z)>p.y;
                    }
            bool show=site.Complete && (saw
                ? town.SawOperator(site)!=null && houses[index].Find("Sawn timber")?.gameObject.activeSelf==true
                : style.colour!=0 && (!banked || site.Kind==Kind.FamilyCottage));
            if(show && saw)
            {
                var operatorRoot=walkers[town.Workers.IndexOf(town.SawOperator(site))].Root;
                var feet=houses[index].InverseTransformPoint(operatorRoot.position);
                if(!operatorRoot.gameObject.activeInHierarchy ||
                    Mathf.Abs(feet.x-BuildingModel.FeedPivot.x)>.09f || Mathf.Abs(feet.z+.806f)>.09f)
                    throw new Exception("Sawyer out of reach "+feet);
            }
            if(site.Kind==Kind.FamilyCottage)
            {
                bool dry=show && !town.MoonUp && town.WeatherToday==Weather.Clear;
                var towels=frame.Find("Washing");
                if(towels) towels.gameObject.SetActive(dry);
                else if(dry) HangWashing(frame,site,style);
            }
            if(child) child.gameObject.SetActive(show);
            if(!show) return null;
            var key=(site.Kind,style.colour,banked);
            if(!trialYards.TryGetValue(key,out var mesh))
            {
                var model=new BuildingModel();
                mesh=Keep(saw ? model.ChipTray() :
                    model.YardFittings(site.Kind==Kind.FamilyCottage,style.colour-1,banked));
                CheckYardBounds(mesh,site.Kind);
                trialYards.Add(key,mesh);
            }
            if(!child)
            {
                var part=Draw("Yard trial",mesh,solidSurface,frame);
                frame.GetComponent<MeshRenderer>().GetPropertyBlock(props);
                part.SetPropertyBlock(props);
            }
            else child.GetComponent<MeshFilter>().sharedMesh=mesh;
            return mesh;
        }
    }

    public sealed partial class ValleyGame
    {
        readonly Dictionary<int,(Mesh frame,Mesh cloth)> dryHomes=new();

        ProofAction CheckWashDay(int step)
        {
            if(step==1)
            {
                temporary=true;
                lightOptions=ValleyLight.All;
                StartValley(null,Town.ElectricVillage());
                paused=true;
                return ProofAction.Hold;
            }
            if(step==50) return ProofAction.Finish;
            int shot=step-2,scene=shot/8,angle=shot%8*45;
            var (name,day,hour,weather)=scene switch
            {
                0=>("Dry",33,12,Weather.Clear),
                1=>("Rain",4,12,Weather.Rain),
                2=>("Snow",50,12,Weather.Snow),
                3=>("Lit",33,23,Weather.Clear),
                4=>("Blackout",33,23,Weather.Clear),
                _=>("Return",33,12,Weather.Clear)
            };
            StreetClock(day,hour,weather);
            town.SetBlackout(scene==4);
            if(scene is 3 or 4 && town.LampLit(-2,4)!=(scene==3)) throw new Exception("Wash street power");
            world.RotateMap(angle-world.Yaw);
            world.Focus(-4,2);
            world.Size=zoom=Screen.width<Screen.height ? 8.25f : 5;
            for(int mode=0;mode<2;mode++)
            {
                reduced=mode!=0;
                world.Refresh(0,reduced,0);
                world.UpdateAtmosphere(0,reduced,false);
                world.CheckStreetWeather(reduced);
                for(int i=0;i<town.Sites.Count;i++)
                {
                    if(town.Sites[i].Kind!=Kind.FamilyCottage) continue;
                    var frame=world.RefreshTrialYard(i);
                    var cloth=world.HangingCloth(i);
                    if(!frame || (cloth!=null)!=(scene is 0 or 5)) throw new Exception("Drying in "+name);
                    if(shot==0 && !reduced)
                    {
                        foreach(var neighbour in dryHomes.Values)
                            if(neighbour.cloth.bounds==cloth.bounds) throw new Exception("Repeated washing");
                        dryHomes.Add(i,(frame,cloth));
                    }
                    var first=dryHomes[i];
                    if(frame!=first.frame || cloth && cloth!=first.cloth) throw new Exception("Changed household");
                }
                if(dryHomes.Count!=3 || world.Yaw!=angle) throw new Exception("Changed wash street");
                if(!reduced || angle==45)
                    LandscapeView((reduced ? "Still" : "")+name+angle+".jpg",Screen.width,Screen.height);
            }
            return ProofAction.Hold;
        }

        Mesh returnedYard,returnedWash;

        ProofAction CheckYards(int step)
        {
            if(step is 1 or 26 or 51 or 68)
            {
                temporary=true;
                StartValley(null,step switch
                {
                    1=>Town.RiverMeadow(9,Difficulty.Normal,true,false),
                    26=>Town.ElectricVillage(),
                    51=>SawyerTrial.Start(),
                    _=>Town.HillsideVillage()
                });
                paused=true;
                return ProofAction.Hold;
            }
            if(step==85) return ProofAction.Finish;
            // The anchor is at the gate side of an even footprint. Frame the
            // middle of the covered rows and leave room for the roof ridge.
            void Frame(Site s)
            {
                var body=Town.Body(s.X,s.Z,s.Facing,s.Kind);
                bool bench=s.Kind==Kind.Sawmill,small=s.Kind==Kind.Cottage;
                world.Focus(bench ? s.X : body.CentreX,bench ? s.Z : body.CentreZ);
                world.View.transform.position+=Vector3.up*(bench ? .52f : small ? .95f : 1.33f);
                world.Size=zoom=Screen.width<Screen.height ? (bench ? 6.2f : small ? 3.85f : 5.3f)
                    : bench ? 2.4f : small ? 2.13f : 2.85f;
            }
            if(step>=69)
            {
                bool gable=step>=77;
                int turn=(step-69)%8*45;
                int home=town.Sites.FindIndex(s=>gable ? s.Kind==Kind.FamilyCottage : s.Kind==Kind.Cottage && s.X==-4);
                var house=town.Sites[home];
                house.ResidentFaces=3;
                world.RotateMap(turn-world.Yaw);
                Frame(house);
                world.Refresh(0,true);
                var fittings=world.RefreshTrialYard(home);
                if(gable ? !fittings || fittings.name!="Banked wash line" : fittings!=null)
                    throw new Exception("Bank covered sill");
                LandscapeView((gable ? "HillFamily" : "HillTurf")+turn+".jpg",Screen.width,Screen.height);
                return ProofAction.Hold;
            }
            bool saw=step>=52;
            int shot=saw ? step-52 : (step-2)%25;
            bool family=!saw && step>=27;
            int index=town.Sites.FindIndex(s=>saw ? s.Kind==Kind.Sawmill :
                family ? s.Kind==Kind.FamilyCottage && s.X==-5 : s.Kind==Kind.Cottage && s.X==6);
            var site=town.Sites[index];
            int angle=shot%8*45;
            string name;
            if(saw)
            {
                if(shot==0)
                {
                    SawyerTrial.Wait(town,()=>town.SawOperator(site)!=null,"begin cut");
                    var worker=town.SawOperator(site);
                    int half=worker.Timer/2;
                    world.Refresh(0,false);
                    if(world.RefreshTrialYard(index)) throw new Exception("Chips before blade contact");
                    SawyerTrial.Wait(town,()=>worker.Timer<=half,"halfway through cut");
                }
                if(shot==8) SawyerTrial.Wait(town,()=>site.MadeToday==2,"finish cut");
                SawyerTrial.Count(town);
                if((SawyerTrial.Operator(town)!=null)!=(shot<8)) throw new Exception("Saw shift");
                name=shot<8 ? "Cut" : "Rest";
            }
            else
            {
                site.ResidentFaces=shot switch { 20=>0, 21=>12, 22=>1, _=>3 };
                site.Furnished=shot>=16 && shot<20;
                if(site.Furnished) angle=(shot-16)*90;
                if(shot>=20) angle=family ? 45 : 0;
                name=(family ? "Family" : "Turf")+(shot switch
                {
                    <8=>"Before", <16=>"After", <20=>"Table", 20=>"Empty", 21=>"Swap", 22=>"Solo", _=>"Return"
                });
            }
            world.RotateMap(angle-world.Yaw);
            Frame(site);
            // Settle the walk to the new station before freezing the camera sequence.
            world.Refresh(saw && shot%8==0 ? .4f : 0,!saw || shot>=8);
            if(!saw && (world.CottageDetail(index)!=null)!=(shot!=20)) throw new Exception("Home occupancy");
            if(saw && shot==0) LandscapeView("Bench0.jpg",Screen.width,Screen.height);
            if(saw || shot>=8)
            {
                var mesh=world.RefreshTrialYard(index);
                if((mesh!=null)!=(saw ? shot<8 : shot!=20)) throw new Exception("Yard visibility");
                if(!saw)
                {
                    if(shot==8) returnedYard=mesh;
                    if((mesh==returnedYard)!=(shot<20 || shot>=22)) throw new Exception("Yard identity");
                    if(family)
                    {
                        var cloth=world.HangingCloth(index);
                        if(shot==8) returnedWash=cloth;
                        if((cloth!=null)!=(shot!=20) || shot==22 && cloth.vertexCount*2!=returnedWash.vertexCount ||
                            shot==23 && cloth!=returnedWash) throw new Exception("Household washing "+shot);
                    }
                }
            }
            LandscapeView(name+angle+".jpg",Screen.width,Screen.height);
            return ProofAction.Hold;
        }
    }
}
#endif
