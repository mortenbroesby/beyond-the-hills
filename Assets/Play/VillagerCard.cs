using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool workerDetails;

        Site WorkLocation(Worker w)
        {
            if(w.Task==Work.FetchFood)
                return town.Sites.Find(s=>s.X==w.PickupX && s.Z==w.PickupZ);
            if(w.Task==Work.Idle)
            {
                foreach(var workplace in town.Sites)
                    if(workplace.HutFace==w.Face || workplace.HarvestFace==w.Face) return workplace;
                return null;
            }
            return (uint)w.SiteIndex<town.Sites.Count ? town.Sites[w.SiteIndex] : null;
        }

        (string action,string route)? DeliveryLines(Worker w)
        {
            if(w.Task==Work.Out && w.Cargo is Good.Plank or Good.Stone or Good.Flour or Good.Grain &&
                (uint)w.SiteIndex<town.Sites.Count)
                return ($"Carrying {w.LoadCount} {w.Cargo.ToString().ToLowerInvariant()}",
                    $"Stores → {SiteName(town.Sites[w.SiteIndex])}");
            int number=town.FoodPickupNumber(w);
            if(number<=0) return null;
            bool collecting=w.Task==Work.FetchFood;
            var good=collecting ? w.Product : w.Cargo;
            string source=good switch { Good.Grain=>"Farm", Good.Flour=>"Windmill", _=>"Bakery" };
            string destination=w.Task==Work.Back || w.SiteIndex==0 ? "Hall" : SiteName(town.Sites[w.SiteIndex]);
            string action=collecting ? "Collecting" : "Carrying";
            string unit=good switch { Good.Grain=>"sheaf", Good.Flour=>"flour sack", _=>"loaf" };
            return ($"{action} {(collecting ? 1 : w.LoadCount)} {unit}",
                $"{source} #{number} → {destination}");
        }

        string WorkLine(Worker w,Site place)
        {
            if(w.Task is Work.Out or Work.Chop or Work.Processing)
            {
                switch(w.Purpose)
                {
                    case WorkPurpose.Help: return w.Product==Good.Plank ?
                        "Helping a building project before hauling again." : "Helping with supper before hauling again.";
                    case WorkPurpose.Winter: return "Preparing a third supper for winter.";
                    case WorkPurpose.Supper: return "Keeping enough food for the next two suppers.";
                    case WorkPurpose.Heat: return "The village needs logs for winter fires.";
                    case WorkPurpose.Build: return w.Product==Good.Stone ?
                        "A building project needs stone." : "A building project needs planks.";
                }
            }
            if(town.Companion(w) is Worker friend) return CompanyLine(w,friend);
            if(w.Task==Work.CarrySheaf && w.Produce.FieldRoot())
                return $"{w.Produce.Use()} · 1 mixed seed";
            if(w.Task==Work.Idle && place!=null)
            {
                if(place.Suspended) return "Work is paused here.";
                if(place.Shift.Observed==0) return "Available for the next shift.";
                return place.Shift.Last switch {
                    SiteActivity.Flour => "Waiting for flour from the mill.",
                    SiteActivity.Grain => "Waiting for grain from the harvest.",
                    SiteActivity.Trees => "Waiting for trees to mature.",
                    SiteActivity.Growing => "Waiting for crops to ripen.",
                    SiteActivity.Seeds => "Needs seeds before planting.",
                    SiteActivity.Rack => "The log rack needs a pickup.",
                    SiteActivity.Full => "Make room in village storage.",
                    SiteActivity.Stocked or SiteActivity.Target => "Enough in stock for now.",
                    SiteActivity.Route => "Needs a clear path to the gate.",
                    _ => "Available for the next shift."
                };
            }
            if(w.Task==Work.Idle) return town.IsHauler(w) ? "Ready for the next pickup." : "Available for village work.";
            if(w.Task==Work.Fishing) return "Bringing fish back for supper.";
            if(w.Task==Work.FetchHall) return "Collecting logs for the hall.";
            if(w.Task is Work.FetchLog or Work.HaulLog) return "Supplying the sawmill with logs.";
            if(w.Task==Work.Back) return w.Cargo!=Good.None ? "Taking supplies to the hall." : "Heading back to the village.";
            if(place!=null && (w.Task is Work.Rest or Work.Sleeping || w.Task==Work.Visit && place==town.HomeOf(w))) return "Home · "+SiteName(place);
            if(place!=null) return (place.Complete ? "Workplace · " : "Building ")+SiteName(place);
            return w.Task is Work.Rest or Work.Sleeping ? "Resting before the next shift." : town.Mood(w);
        }

        void VillagerCard(Worker w,float x,float y)
        {
            bool steward=follow==town.Steward;
            string job=town.Profession(w) ?? (town.IsHauler(w) ? "Hauler" : "Villager");
            var place=WorkLocation(w);
            var prior=alignment;
            alignment=TextAnchor.MiddleLeft;
            Portrait(follow,x+2,y+5,78);
            Label(x+92,y+1,174,32,w.Name,24,true,Cream,titleFont);
            Label(x+92,y+32,221,24,steward ? "Mayor · "+job : job,17,true,Gold);
            Label(x+92,y+56,221,24,$"{town.Happiness(w)}% happy · {town.Mood(w)}",15,false,new Color(.72f,.86f,.86f));
            Rule(x+1,y+192,314);
            if(workerDetails)
            {
                alignment=TextAnchor.MiddleCenter;
                string lesson=town.ShingleLesson(w);
                bool craft=lesson!="";
                Label(x,y+94,316,craft ? 22 : 26,ToolName(w)+(w.FishingSkill>0 ? $" · Fishing {w.FishingSkill}/3" : ""),17,true,Gold);
                Label(x,y+(craft ? 116 : 122),316,craft ? 22 : 28,$"Build {w.Practice[(int)Gear.Hammer]}/{Worker.Trained}  ·  Fell {w.Practice[(int)Gear.Axe]}/{Worker.Trained}  ·  Mine {w.Practice[(int)Gear.Pickaxe]}/{Worker.Trained}",16);
                if(craft) Label(x,y+138,316,24,lesson,15,true,Gold);
                Label(x,y+(craft ? 162 : 151),316,craft ? 26 : 38,w.Warnings>0 ? $"Warnings {w.Warnings}/{Town.WarningLimit}" :
                    town.Happiness(w)<100 ? town.Mood(w) :
                    town.ColdWork ? "Cold night · Work bonus paused" : $"{town.WorkSaving(w)}% less village work time",16);
            }
            else
            {
                if(w.Cargo!=Good.None) ItemPicture(new PackSlot {Good=w.Cargo,Count=w.LoadCount},x+8,y+111,66);
                else if(place!=null) WorkshopPicture(place.Kind,new Rect(x,y+99,84,84),place);
                else ActionIcon(x+10,y+111,62,ActivityArt(w.Task));
                var trip=DeliveryLines(w);
                string action=trip.HasValue ? trip.Value.action : w.Task==Work.Idle ? place!=null ? BuildingName(place.Kind) : "Between jobs" :
                    w.Task==Work.Processing && w.Product!=Good.None ? w.Product switch {
                        Good.Bread=>"Baking bread", Good.Flour=>"Milling grain", Good.Plank=>"Sawing planks",
                        Good.Stone=>"Quarrying stone", _=>Activity(w) } : Activity(w);
                Label(x+92,y+93,222,42,action,action.Length>19 ? 16 : 20,true,Gold);
                Label(x+92,y+129,222,58,trip?.route ?? WorkLine(w,place),16);
            }
            alignment=prior;
            SiteButton(MapCommand.WorkDetails,x,y+200,87,workerDetails ? "Work" : "Details",size:16);
            SiteButton(steward ? MapCommand.Mayor : MapCommand.Appoint,x+93,y+200,141,steward?"Mayor":"Appoint mayor",size:16);
            SiteButton(MapCommand.NextResident,x+240,y+200,76,"Next",size:16);
            if(town.NeighboursOpen && Button(x,y+248,316,"Neighbour book",true,size:16)) OpenNeighbour(follow);
        }
    }
}
