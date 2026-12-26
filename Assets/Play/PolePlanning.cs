using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void PoleMode()
        {
            Map();
            Deselect();
            tool=Tool.Poles;
            toast="";
        }

        void PickPole(Vector2 point,Vector2Int cell)
        {
            // A post can be much taller than its ground tile. Let a tap on its shaft
            // select it too, while keeping the bases of neighbouring poles distinct.
            float best=Min(12*scale,Screen.height/(4*world.Size));
            bool wind=tool==Tool.Wind;
            if(wind ? town.HasTurbine(cell.x,cell.y) : town.HasPole(cell.x,cell.y)) best=0;
            foreach(var post in wind ? town.Turbines : town.Poles)
            {
                var foot=world.PoleScreen(post.X,post.Z,0);
                var axis=world.PoleScreen(post.X,post.Z,wind ? 3.75f : 2.45f)-foot;
                float along=Clamp01(Vector2.Dot(point-foot,axis)/Max(1,axis.sqrMagnitude));
                float distance=Vector2.Distance(point,foot+axis*along);
                if(distance>=best) continue;
                best=distance;
                cell=new Vector2Int(post.X,post.Z);
            }
            target=cell;
            toast="";
        }

        void PolePanel(float x,float y)
        {
            var current=town.PowerGrid();
            var after=current;
            Pole? change=null;
            string issue=null;
            bool remove=false;
            if(target is Vector2Int cell)
            {
                remove=town.HasPole(cell.x,cell.y);
                issue=town.PoleIssue(cell.x,cell.y,remove);
                if(town.Known(cell.x,cell.y)) world.Preview(cell.x,cell.y,Kind.Hall,issue==null);
                else world.HideGarden();
                if(remove || town.PoleGround(cell.x,cell.y))
                {
                    change=new Pole(cell.x,cell.y);
                    after=town.PowerGrid(change);
                }
            }
            else world.HideGarden();
            world.ShowPoles(change,issue==null);
            Card(x,y-101,370,158);
            string stock=$"Spare planks {town.SparePlanks}   ·   Wire {town.Wire}";
            string summary=$"Poles {after.Poles.Count}   ·   Grids {after.Groups}   ·   Mills linked {after.Leads.Count}";
            string hint=$"Tap land or a post · Poles {Town.PoleRange} tiles, mills {Town.LeadRange}";
            if(change.HasValue)
            {
                int lost=current.Leads.Count-after.Leads.Count;
                bool isolated=!remove && after.Groups>current.Groups;
                foreach(var link in after.Leads)
                    if(link.Post.X==change.Value.X && link.Post.Z==change.Value.Z) isolated=false;
                int detached=0;
                void CheckLead(int px,int pz)
                {
                    if(after.Nearest(px,pz) is Pole lead)
                    {
                        if(lead.X==change.Value.X && lead.Z==change.Value.Z) isolated=false;
                    }
                    else if(current.Nearest(px,pz)!=null) detached++;
                }
                foreach(var t in town.Turbines) CheckLead(t.X,t.Z);
                foreach(var m in town.Machines) CheckLead(m.X,m.Z);
                hint=detached>0 ? $"Detached: {detached} devices · {lost} mills" : lost>0 ? $"Disconnected mills: {lost}  ·  Grids: {after.Groups}" :
                    isolated ? "Isolated post · No links in range" : summary;
            }
            Label(x+8,y-97,354,30,remove ? "Recover 1 plank + 1 wire" : "Power pole · 1 plank + 1 wire",19,true,Gold);
            Label(x+7,y-68,356,28,issue ?? hint,16,true);
            Label(x+7,y-40,356,31,target.HasValue ? stock : summary,15);
            if(Button(x+9,y+3,221,remove ? "Remove pole" : "Place pole",true,change.HasValue && issue==null))
            {
                var p=change.Value;
                if(town.ChangePole(p.X,p.Z,remove)) target=null;
                return;
            }
            if(Button(x+237,y+3,124,target.HasValue ? "Cancel" : "Done"))
            {
                if(target.HasValue) target=null;
                else Map();
            }
        }
    }
}
