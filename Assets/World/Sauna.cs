using System.Collections.Generic;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        Material saunaMist;
        readonly Dictionary<Worker,(Transform deck,int seat)> saunaSeats=new();

        void ShowSauna(Site site,Transform house,Service service,bool reduced,bool known)
        {
            bool occupied=false;
            if(!site.Suspended)
                foreach(var worker in town.Workers)
                {
                    if(worker.Task!=Work.Recreation) continue;
                    int seat=town.SaunaSeat(worker,site);
                    if(seat<0) continue;
                    saunaSeats.Add(worker,(house,seat));
                    occupied=true;
                }
            if(service.Lit!=occupied)
            {
                if(known && occupied && !reduced)
                {
                    var vent=house.TransformPoint(BuildingModel.SteamVent);
                    TradeContact(TradeSound.Steam,new Vector2(vent.x,-vent.z),site);
                }
                if(!service.Barrel) service.Barrel=house.Find("Structure").GetComponent<MeshRenderer>();
                service.Barrel.GetPropertyBlock(props);
                props.SetFloat("_Sauna",occupied ? 2 : 1);
                service.Barrel.SetPropertyBlock(props);
                service.Lit=occupied;
            }
            if(!occupied || reduced)
            {
                if(service.Steam) service.Steam.enabled=false;
                return;
            }
            if(!saunaMist)
            {
                saunaMist=Keep(new Material(Resources.Load<Shader>("Hearth")));
                saunaMist.EnableKeyword("PRESSURE_STEAM");
            }
            saunaMist.SetFloat("_Clock",clock*.42f);
            if(!service.Steam) service.Steam=Draw("Sauna steam",quad,saunaMist,house);
            service.Steam.enabled=true;
            var plume=service.Steam.transform;
            plume.rotation=View.transform.rotation;
            plume.localScale=new Vector3(1.16f,1.22f,1);
            plume.position=house.TransformPoint(BuildingModel.SteamVent)-View.transform.right*(1.16f*.31f);
        }

        bool SeatGuest(Walker actor,Worker guest)
        {
            if(!saunaSeats.TryGetValue(guest,out var place)) return false;
            var seat=place.deck.TransformPoint(BuildingModel.JettySeat(place.seat));
            actor.Root.position=seat-Vector3.up*(.43f*actor.Model.Stature);
            actor.Heading=-place.deck.forward;
            return true;
        }

#if VALLEY_PROOF
        internal void CheckSauna(int index,int expectedGuests,bool reduced)
        {
            var deck=houses[index];
            var sauna=services[deck];
            bool steaming=sauna.Steam && sauna.Steam.enabled;
            if(steaming!=(expectedGuests>0 && !reduced) || sauna.Lit!=(expectedGuests>0))
                throw new System.Exception("Sauna occupancy effects");
            int count=0;
            foreach(var actor in walkers)
            {
                if(!saunaSeats.TryGetValue(actor.Resident,out var place) || place.deck!=deck) continue;
                if(actor.Body is not SkinnedMeshRenderer body)
                    throw new System.Exception("Expected a fitted neighbour on the jetty");
                var joints=body.bones;
                var seat=deck.TransformPoint(BuildingModel.JettySeat(place.seat));
                for(int leg=24;leg<=42;leg+=18)
                {
                    var hip=joints[leg].position;
                    var knee=joints[leg+1].position;
                    var foot=joints[leg+2].position;
                    if(Vector3.Distance(hip,seat)>.14f || Vector3.Dot(knee-hip,-deck.forward)<.16f ||
                       knee.y-foot.y<.16f || Vector3.Dot(body.transform.forward,-deck.forward)<.99f)
                        throw new System.Exception("Sauna seat contact");
                }
                count++;
            }
            if(count!=expectedGuests) throw new System.Exception("Sauna expected "+expectedGuests+", seated "+count);
        }
#endif
    }
}
