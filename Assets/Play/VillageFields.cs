using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void FrameWork(int x,int z)
        {
            world.Focus(x,z);
            world.Size=zoom=narrow ? 5 : 4;
            world.Pan(narrow ? Vector2.up*(Screen.height*.15f) : Vector2.right*(Screen.width*.12f));
        }

        bool staffingFarm,staffHarvest;

        void FieldStaffing(Site farm,float x,float y)
        {
            void Role(float left,bool harvest)
            {
                string name=town.HutWorker(farm,harvest)?.Name ?? "Automatic";
                if(Button(left,y+94,155,(harvest?"Harvest":"Sow & tend")+"\n"+name,staffHarvest==harvest,size:15))
                {
                    staffHarvest=harvest;
                    hutCandidate=null;
                }
            }
            Role(x,false);
            Role(x+161,true);
            StaffPicker(x,y,staffHarvest ? "Choose harvester" : "Choose farmer",staffHarvest);
            if(Button(x,y+200,155,"Automatic",town.HutWorker(farm,staffHarvest)==null))
            {
                town.AutomaticField(site,staffHarvest);
                hutCandidate=null;
            }
            if(Button(x+161,y+200,155,"Done")) { staffingFarm=false; hutCandidate=null; }
        }

        bool editingField;
        Vector2Int? fieldStart;
        string fieldIssue;

        void FrameField(Site farm)
        {
            world.Focus(farm.FieldX+(farm.FieldWidth-1)*.5f,farm.FieldZ+(farm.FieldDepth-1)*.5f);
            world.Size=zoom=narrow ? 8 : 5;
            world.Pan(narrow ? Vector2.up*(Screen.height*.16f) : Vector2.right*(Screen.width*.22f));
        }

        static string PolicyName(Planting policy) => policy switch
        {
            Planting.Once=>"One round", Planting.Finish=>"Finish crops", _=>"Repeat"
        };

        void FieldOrders(Site farm,float x,float y)
        {
            if(Button(x,y+94,155,"Next · "+(farm.SowBarley?"Barley":"Wheat"),size:16))
                farm.SowBarley=!farm.SowBarley;
            if(Button(x+161,y+94,155,PolicyName(farm.Policy),size:16))
            {
                town.SetPlanting(site,(Planting)(((int)farm.Policy+1)%3));
                Notice(farm.Policy==Planting.Once ? "One harvest per bed" :
                    farm.Policy==Planting.Finish ? "Tend and harvest without sowing" : "Replant after harvest");
            }
            if(Button(x,y+147,155,farm.SowFirst?"Sow first":"Harvest first",farm.SowFirst,size:16))
                farm.SowFirst=!farm.SowFirst;
            if(Button(x+161,y+147,155,farm.Extended?"Release land":"Mark field",!farm.Extended,size:16))
            {
                if(farm.Extended)
                {
                    if(!town.ClearField(site)) Notice("Choose Finish crops and let the field empty");
                    else FrameWork(farm.X,farm.Z);
                }
                else
                {
                    tool=Tool.Field;
                    target=fieldStart=null;
                    world.Focus(farm.X,farm.Z);
                    zoom=narrow ? 14 : 9;
                }
            }
            if(Button(x,y+200,316,"Done")) editingField=false;
        }

        void PreviewField(Vector2Int start,Vector2Int end)
        {
            fieldStart=start;
            target=end;
            fieldIssue=town.FieldIssue(site,start.x,start.y,end.x,end.y);
            world.FieldGuide(Mathf.Min(start.x,end.x),Mathf.Min(start.y,end.y),
                Mathf.Abs(end.x-start.x)+1,Mathf.Abs(end.y-start.y)+1,fieldIssue==null);
        }

        void FieldControls(float x,float y)
        {
            bool ready=target.HasValue && fieldStart.HasValue;
            PanelSurface(new Rect(x,y-66,370,122));
            string title="Drag or tap two corners";
            if(ready)
            {
                var d=target.Value-fieldStart.Value;
                title=$"{Mathf.Abs(d.x)+1} × {Mathf.Abs(d.y)+1} · "+(town.Sites[site].SowBarley?"Barley":"Wheat");
            }
            Label(x,y-62,370,28,title,18,true,Gold);
            Label(x,y-34,370,31,ready ? fieldIssue ?? "One grain seed per bed when sown" :
                "Up to 6 tiles within 6 steps of the farm",16);
            if(Button(x+6,y+4,148,"Confirm",true,ready && fieldIssue==null)) ConfirmTool();
            if(Button(x+160,y+4,98,"Reset",false,ready,16)) { fieldStart=target=null; world.HidePreview(); }
            if(Button(x+264,y+4,100,"Cancel",size:16)) Map();
        }

        void FieldReport(Site farm,float x,float y)
        {
            string Crop(int n) => n==0 ? "Empty" : n==Site.Ripe ? "Ripe" : n==Site.NeedsCare ? "Needs care" :
                n<Site.NeedsCare ? $"Shoots · {SimulationClock.NormalSeconds(Site.NeedsCare-n)}s" : $"Tended · {SimulationClock.NormalSeconds(Site.Ripe-n)}s";
            if(farm.Extended || farm.SowBarley || farm.BarleyBeds!=0 || farm.Policy!=Planting.Repeat)
            {
                int ripe=0,care=0,planted=0;
                for(int i=0;i<farm.Beds.Length;i++)
                {
                    if(farm.Beds[i]>0) planted++;
                    if(farm.Beds[i]==Site.Ripe) ripe++;
                    if(farm.Beds[i]==Site.NeedsCare && !farm.IsBarley(i)) care++;
                }
                Label(x,y+91,316,24,$"{planted}/{farm.Beds.Length} sown  ·  {care} need care  ·  {ripe} ripe",16,true,Gold);
                Label(x,y+115,316,27,$"{PolicyName(farm.Policy)}  ·  Gate {farm.ReadyCount}/1  ·  {town.GrainSeeds} seeds",15);
                return;
            }
            Label(x,y+91,316,24,$"1  {Crop(farm.Beds[0])}     2  {Crop(farm.Beds[1])}",16,true,Gold);
            Label(x,y+115,316,27,$"Gate {farm.ReadyCount}/1  ·  Hall {town.Available(Good.Grain)} grain  ·  {town.GrainSeeds} seeds",15);
        }
    }
}
