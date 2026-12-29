using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        // Project the same horizontal distances used by PoleGrid onto the terrain.
        sealed class ReachGuide : UnityEngine.UIElements.VisualElement
        {
            readonly Vector2[] rim=new Vector2[48];
            Color stroke;
            public ReachGuide()
            {
                generateVisualContent+=context=>
                {
                    var p=context.painter2D;
                    p.BeginPath();
                    p.MoveTo(rim[0]);
                    for(int i=1;i<rim.Length;i++) p.LineTo(rim[i]);
                    p.ClosePath();
                    p.fillColor=new Color(stroke.r,stroke.g,stroke.b,.045f);
                    p.Fill();
                    p.strokeColor=stroke;
                    p.lineWidth=2;
                    p.Stroke();
                };
                style.overflow=UnityEngine.UIElements.Overflow.Hidden;
            }

            public void Project(ValleyGame game,Pole post,int radius,Color colour)
            {
                stroke=colour;
                for(int i=0;i<rim.Length;i++)
                {
                    float angle=2*PI*i/rim.Length;
                    var point=game.world.Ground(post.X+radius*Cos(angle),post.Z+radius*Sin(angle));
                    rim[i]=game.HudPoint(game.world.View.WorldToScreenPoint(point))-new Vector2(0,68);
                }
                MarkDirtyRepaint();
            }
        }

        string GridReading(PoleGrid grid,Pole p)
        {
            int root=grid.GroupAt(p.X,p.Z),number=0;
            if(root<0) return "Off grid";
            for(int i=0;i<=root;i++)
            {
                var post=grid.Poles[i];
                if(grid.GroupAt(post.X,post.Z)==i) number++;
            }
            var flow=town.PowerAt(p.X,p.Z);
            return $"Grid {number} now · Supply {flow.Generation} · Demand {flow.Demand} · Unmet {flow.Demand-flow.Used}";
        }

        void PowerReach(float x,float top,Pole? proposal,bool posts)
        {
            var grid=town.PowerGrid();
            Color teal=new Color32(102,226,217,208);
            void Ring(Pole p,int radius,Color colour)
            {
                var centre=world.Centre;
                if(Abs(centre.x-p.X)>radius+world.Size*(Aspect+2)+8 ||
                    Abs(centre.y-p.Z)>radius+world.Size*(Aspect+2)+8) return;
                Visual<ReachGuide>(new Rect(0,68,W,H-68)).Project(this,p,radius,colour);
            }
            Pole? source=null;
            bool joining=false;
            int group=-1;
            if(proposal is Pole cell)
            {
                if(!posts) source=grid.Nearest(cell.X,cell.Z);
                else if(town.HasPole(cell.X,cell.Z)) source=cell;
                else
                {
                    foreach(var p in grid.Poles)
                    {
                        int dx=p.X-cell.X,dz=p.Z-cell.Z;
                        if(dx*dx+dz*dz>Town.PoleRange*Town.PoleRange) continue;
                        int next=grid.GroupAt(p.X,p.Z);
                        if(group>=0 && next!=group) { joining=true; break; }
                        group=next;
                        source=p;
                    }
                }
            }
            foreach(var p in grid.Poles)
            {
                bool linked=source is Pole near && p.X==near.X && p.Z==near.Z;
                if(posts && proposal.HasValue) continue;
                Ring(p,posts ? Town.PoleRange : Town.LeadRange,linked ? Gold : teal);
            }
            if(posts && proposal is Pole selected)
            {
                Ring(selected,Town.PoleRange,Gold);
                Ring(selected,Town.LeadRange,teal);
            }
            string reading=joining ? "Would join grids · See Networks for live totals" :
                source is Pole lead ? GridReading(grid,lead) :
                proposal.HasValue ? posts ? "New grid · No other poles in reach" : "Off grid · No pole in reach" :
                posts ? $"Pole span {Town.PoleRange} tiles · Device reach {Town.LeadRange} tiles" :
                $"Device reach {Town.LeadRange} tiles · Select a location";
            bool legend=posts && proposal.HasValue;
            HudPanel(x,top-(legend ? 62 : 39),370,legend ? 59 : 36);
            if(legend)
            {
                Label(x+5,top-61,180,25,$"Pole span · {Town.PoleRange} tiles",14,true,Gold);
                Label(x+185,top-61,180,25,$"Device · {Town.LeadRange} tiles",14,true,teal);
            }
            Label(x+3,top-39,364,36,reading,15,true,Cream);
        }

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
            PowerReach(x,y-101,change,true);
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
                foreach(var m in town.Machines)
                    if(m.Kind is not (Machine.Engine or Machine.Boiler)) CheckLead(m.X,m.Z);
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
