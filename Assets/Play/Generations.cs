using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        int generationIndex, successorIndex;

        int NextGraduate(int start)
        {
            for(int offset=1;offset<=town.Adults;offset++)
            {
                int i=(start+offset)%town.Adults;
                var w=town.Workers[i];
                if(i!=generationIndex && w.FirstBuildDay>0 && w.Predecessor==0 && !w.Retired) return i;
            }
            return -1;
        }

        void Generations(float x,float y,float width)
        {
            var elder=town.Workers[generationIndex];
            float half=(width-6)/2;
            void Life(int index,float top)
            {
                var w=town.Workers[index];
                var home=town.HomeOf(w);
                Outline(new Rect(x,top,width,106),FjordInk,Line,14,1);
                Portrait(index,x+8,top+14,69);
                float left=x+84,span=width-89;
                Label(left,top+4,span,31,w.Name+" · "+(town.Profession(w) ?? "Villager"),18,true,Gold,titleFont);
                Label(left,top+36,span,28,w.Born>0 ? $"Born day {w.Born} · Adult day {w.AdultSince}" :
                    $"Joined day {w.AdultSince} · {town.Day-w.AdultSince} dawns here",15);
                string bed=home==null ? "Hall floor" : "Home #"+home.Number;
                Label(left,top+66,span,28,bed+" · "+(w.FirstBuildDay>0 ? "First build day "+w.FirstBuildDay :
                    w.Born>0 ? "No builds yet" : $"Hammer {w.Practice[(int)Gear.Hammer]}/{Worker.Trained}"),15);
            }

            Life(generationIndex,y);
            if(page==2)
            {
                int count=town.Adults;
                if(Button(x,y+114,half,"Previous",size:16)) generationIndex=(generationIndex+count-1)%count;
                if(Button(x+half+6,y+114,half,"Next",size:16)) generationIndex=(generationIndex+1)%count;
                Label(x,y+170,width,32,elder.Retired ? $"Retired on day {elder.RetirementDay}" :
                    elder.BuilderSlot>0 ? $"Builder · Post {elder.BuilderSlot}" : "Building history",19,true,Gold,titleFont);
                string history=elder.Predecessor!=0 ? $"Took over from {town.PredecessorName(elder)} on day {elder.InheritedDay}" :
                    elder.Born>0 ? $"{town.Day-elder.Born} dawns since birth" : $"Day {town.Day} · {town.CurrentSeason}";
                Label(x,y+205,width,29,history,16);
                if(elder.Retired)
                    Label(x,y+244,width,38,town.SuccessorName(elder)+" took over the post.",17,true);
                else
                {
                    int next=NextGraduate(-1);
                    string reason=elder.BuilderSlot==0 ? "Name a builder at the hall to hand over a post." :
                        Personal ? "Switch to Village to arrange retirement." :
                        town.Day<elder.AdultSince+Town.SeasonDays ? $"Retirement opens on day {elder.AdultSince+Town.SeasonDays}." :
                        next<0 ? "A local child must grow up and finish a build." :
                        "Choose who will take this post.";
                    Label(x,y+241,width,52,reason,16,true);
                    if(!Personal && elder.BuilderSlot>0 && Button(x,y+303,width,"Hand over",true,
                        next>=0 && town.Day>=elder.AdultSince+Town.SeasonDays,17))
                    {
                        successorIndex=next;
                        page=3;
                    }
                }
                if(Button(x,y+365,width,"Back to households",size:16)) Back();
                return;
            }

            var heir=town.Workers[successorIndex];
            Life(successorIndex,y+114);
            string issue=town.HandoverIssue(elder,heir);
            bool ready=!Personal && issue=="";
            if(page==3)
            {
                int next=NextGraduate(successorIndex);
                if(Button(x,y+228,width,"Another successor",false,next!=successorIndex,16)) successorIndex=next;
                Label(x,y+279,width,68,ready ? $"{heir.Name} can take builder post {elder.BuilderSlot}." : issue,17,true,Gold);
                if(Button(x,y+365,half,"Back",size:16)) Back();
                if(Button(x+half+6,y+365,half,"Review",true,ready,17)) page=4;
                return;
            }

            Label(x,y+226,width,37,$"{heir.Name} takes builder post {elder.BuilderSlot}.",18,true,Gold);
            Label(x,y+263,width,73,$"{elder.Name} retires permanently. One fewer worker.\nBoth keep their beds, meals and belongings.",16,true);
            if(Button(x,y+365,half,"Retire now",enabled:ready,size:16,destructive:true) && town.RetireBuilder(elder,heir)) page=2;
            if(Button(x+half+6,y+365,half,"Cancel",size:16)) Back();
        }
    }
}
