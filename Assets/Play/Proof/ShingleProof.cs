#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        string shingleFork;

        void CompareShinglePortraits()
        {
            var ordinary=world.BuildPortrait(Kind.Bakery);
            var green=world.BuildPortrait(Kind.Bakery,greenShingles:true);
            int size=ordinary.width;
            var sheet=new Texture2D(size*2,size,TextureFormat.RGBA32,false);
            var previous=RenderTexture.active;
            try
            {
                RenderTexture.active=ordinary;
                sheet.ReadPixels(new Rect(0,0,size,size),0,0,false);
                RenderTexture.active=green;
                sheet.ReadPixels(new Rect(0,0,size,size),size,0,false);
                var pixels=sheet.GetPixels32();
                int changed=0;
                for(int y=0;y<size;y++)
                for(int x=0;x<size;x++)
                {
                    int i=y*size*2+x;
                    if(pixels[i+size].g>pixels[i].g+10) changed++;
                }
                if(changed<size*size/100) throw new Exception("Missing green roof in portrait "+changed);
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(folder,"Portraits.png"),sheet.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active=previous;
                Destroy(sheet);
            }
        }

        ProofAction CheckShingles(int step)
        {
            if(step<=19) return CheckTrailFamily(step);
            void Check(bool ok,string reason)
            {
                if(!ok) throw new Exception("Shingles "+step+" · "+reason);
            }
            void Wait(Func<bool> ready,string why)
            {
                for(int i=0;i<3200 && !ready();i++) town.Tick(.05f);
                Check(ready(),why+" · "+town.Sites[^1].Status);
            }
            void Capture(string name)
            {
                toast="";
                world.Refresh(.3f,true);
                RefreshScreen();
                Shot(name);
            }
            void Plan(bool riverside)
            {
                int count=town.Sites.Count;
                PlaceMode(Kind.Bakery);
                for(int r=0;r<=16 && town.Sites.Count==count;r++)
                for(int dz=-r;dz<=r && town.Sites.Count==count;dz++)
                for(int dx=-r;dx<=r && town.Sites.Count==count;dx++)
                {
                    if(Math.Max(Math.Abs(dx),Math.Abs(dz))!=r) continue;
                    int x=(riverside ? 6 : -5)+dx,z=(riverside ? 7 : 0)+dz;
                    if(!town.CanPlace(Kind.Bakery,x,z)) continue;
                    target=new Vector2Int(x,z);
                    PreviewPlan(target.Value);
                    ConfirmTool();
                }
                Check(town.Sites.Count==count+1 && site==count,"place bakery");
            }
            void Assign(int index)
            {
                for(int i=0;i<town.Workers.Count && CandidateIndex()!=index;i++) PressOrder(MapCommand.NextWorker);
                PressOrder(MapCommand.Assign,"Assign "+town.Workers[index].Name);
            }
            if(step is >=23 and <=38)
            {
                bool taught=step>=31;
                int angle=(step-23)%8*45;
                if(angle==0)
                {
                    StartValley(ValleySave.Parse(shingleFork));
                    Plan(true);
                    PressOrder(MapCommand.Builders);
                    if(taught) PressOrder(MapCommand.BuilderSlot,town.Workers[6].Name);
                    PressOrder(MapCommand.AutoBuilder);
                    PressOrder(MapCommand.DoneBuilder);
                    Deselect();
                    Wait(()=>town.Sites[^1].Complete,"finish second bakery");
                    var oven=town.Sites[^1];
                    Check(oven.GreenShingles==taught && !town.Sites[^2].GreenShingles,"distinct roofs");
                    if(taught) Check(oven.RoofBuilder==town.TrailJunior+1 && oven.RoofTeacher==town.TrailLead+1,"credit");
                    Debug.Log($"VALLEY bakery {oven.X},{oven.Z} · {town.RoofCredit(oven)}");
                    Check(Save(),"roof save");
                    StartValley(saved);
                }
                var bakery=town.Sites[^1];
                world.RotateMap(angle-world.Yaw);
                FrameWorkshop(bakery.X,bakery.Z,3.3f);
                Capture((taught ? "Green" : "Ordinary")+angle);
                return ProofAction.Hold;
            }
            switch(step)
            {
                case 20:
                    town.SetHaulers(0);
                    town.SetStock(Good.Plank,8);
                    town.SetStock(Good.Stone,8);
                    town.SetStock(Good.Bread,20);
                    town.SetStock(Good.Flour,0);
                    Wait(()=>town.Workers[6].Task==Work.Idle && town.Workers[7].Task==Work.Idle,"cousins home");
                    SelectWorker(6);
                    PressOrder(MapCommand.WorkDetails);
                    Capture("Teacher");
                    break;
                case 21:
                    Plan(false);
                    PressOrder(MapCommand.Crew);
                    PressOrder(MapCommand.Builders);
                    Assign(7);
                    PressOrder(MapCommand.BuilderSlot,"Auto 2");
                    Assign(6);
                    Check(town.Builder(1)==town.Workers[7] && town.Builder(2)==town.Workers[6],"crew");
                    Capture("Crew");
                    break;
                case 22:
                    PressOrder(MapCommand.DoneBuilder);
                    Deselect();
                    Wait(()=>town.Sites[^1].Complete,"shared job");
                    Check(!town.Sites[^1].GreenShingles && town.Workers[7].ShingleTeacher==town.TrailLead+1,"lesson");
                    town.Suspend(town.Sites.Count-1);
                    Wait(()=>town.Workers[6].Task==Work.Idle && town.Workers[7].Task==Work.Idle,"ready for next");
                    Check(Save(),"lesson save");
                    shingleFork=JsonUtility.ToJson(saved);
                    SelectWorker(7);
                    PressOrder(MapCommand.WorkDetails);
                    Capture("Learner");
                    break;
                case 39:
                    var shop=town.Sites[^1];
                    Check(shop.GreenShingles && town.RoofCredit(shop)==town.Workers[7].Name+" learnt from "+town.Workers[6].Name,
                        "restored credit");
                    CompareShinglePortraits();
                    town.SetStock(Good.Bread,0);
                    town.SetStock(Good.Flour,1);
                    Wait(()=>shop.MadeToday==2,"ordinary batch");
                    Check(town.Available(Good.Flour)==0 && shop.Stores[(int)Good.Flour]==0 &&
                        shop.ReadyCount+town.Carried(Good.Bread)==2,"one sack for two loaves");
                    Wait(()=>town.Available(Good.Bread)==2,"deliver both loaves");
                    Debug.Log("VALLEY one flour sack baked and both loaves delivered");
                    SelectSite(town.Sites.Count-1,true);
                    Check(WorkplaceOpen,"bakery inspector");
                    Capture("Village");
                    break;
                case 40:
                    Deselect();
                    ExecuteMap(MapCommand.Role,0);
                    Check(Personal && town.GuidingHero,"visit as Runa");
                    SelectSite(town.Sites.Count-1,true);
                    Capture("Runa");
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
