using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Panel roadmapOrigin;
        string[] manuscript;
        readonly List<(string status,string title,float top)> chapters=new();
        readonly List<(Rect rect,GUIStyle style,GUIContent text)> paragraphs=new();
        float readOffset,documentHeight,columnWidth,dragOffset;
        Vector2 scrollStart;
        bool contents,draggingList,draggingThumb,scrolled;

        void OpenRoadmap()
        {
            manuscript??=Resources.Load<TextAsset>("Roadmap").text.Split('\n');
            roadmapOrigin=panel;
            JumpToChapter(0);
            Open(Panel.Roadmap);
        }

        void JumpToChapter(int index)
        {
            contents=draggingList=draggingThumb=false;
            readOffset=index==0 ? 0 : chapters[index].top;
        }

        // Measure with the same font and width used to draw, including after rotation.
        void Typeset(float width)
        {
            if(columnWidth==width) return;
            float fraction=documentHeight>0 ? readOffset/documentHeight : 0;
            columnWidth=width;
            paragraphs.Clear();
            chapters.Clear();
            GUIStyle Type(int size,Color colour)
            {
                var style=new GUIStyle(font){font=lettering,fontSize=size,alignment=TextAnchor.UpperLeft};
                style.normal.textColor=colour;
                return style;
            }
            var body=Type(narrow?14:16,Cream);
            var heading=Type(narrow?21:24,Gold);
            var subhead=Type(narrow?16:18,Gold);
            var caption=Type(14,Cream);
            float top=0;
            string status="";
            void Line(string text,GUIStyle style,float gap)
            {
                var content=new GUIContent(text);
                float height=Ceil(style.CalcHeight(content,width));
                paragraphs.Add((new Rect(0,top,width,height),style,content));
                top+=height+gap;
            }
            foreach(string raw in manuscript)
            {
                string text=raw.Trim();
                if(text.Length==0) continue;
                if(text.StartsWith("# ")) { status=text.Substring(2); continue; }
                if(text.StartsWith("## "))
                {
                    if(top>0) top+=20;
                    string title=text.Substring(3);
                    chapters.Add((status,title,top));
                    Line($"{chapters.Count:00}   /   {status}",caption,2);
                    Line(title,heading,10);
                }
                else if(text.StartsWith("### ")) { top+=5; Line(text.Substring(4),subhead,5); }
                else Line(text,body,11);
            }
            documentHeight=top;
            readOffset=fraction*top;
        }

        void ReadRoadmap()
        {
            float width=Min(W-54,626),height=Min(H-76,900);
            float x=(W-width)/2,y=(H-height)/2;
            StonePanel(new Rect(x,y,width,height));
            var area=new Rect(x+10,y+60,width-20,height-118);
            Typeset(area.width-22);
            // Even on a tall screen, the last chapter can align with the top.
            float limit=Max(chapters[chapters.Count-1].top,documentHeight-area.height);
            readOffset=Clamp(readOffset,0,limit);
            int current=chapters.FindLastIndex(c=>c.top<=readOffset+1);
            Label(x+4,y,width-48,31,contents?"Contents":"About & roadmap",20,true,Gold);
            Label(x+4,y+29,width-48,22,contents?"Choose a chapter":chapters[current].status,14);
            if(Button(x+width-44,y+2,44,"×",size:24)) { Back(); return; }
            Box(new Rect(x,y+53,width,1),Brass,0);
            if(contents)
            {
                int columns=area.height<44*chapters.Count && area.width>500 ? 2 : 1;
                int rows=(chapters.Count+columns-1)/columns;
                float row=Min(52,area.height/rows),cell=area.width/columns;
                for(int i=0;i<chapters.Count;i++)
                {
                    var r=new Rect(area.x+i/rows*cell,area.y+i%rows*row,cell-3,row-2);
                    Inset(r,i==current?Moss:Walnut);
                    Label(r.x,r.y,34,r.height,$"{i+1:00}",14,true,Gold);
                    Label(r.x+34,r.y,r.width-40,r.height,chapters[i].title,columns>1 || narrow?14:16);
                    if(GUI.Button(r,GUIContent.none,GUIStyle.none)) { JumpToChapter(i); return; }
                }
                if(Button(x,y+height-46,width,"Back to reading",true)) contents=false;
                return;
            }

            ScrollInput(area,limit,ref readOffset,Event.current);
            ScrollBar(area,limit,readOffset);
            GUI.BeginGroup(area);
            foreach(var line in paragraphs)
            {
                if(line.rect.yMax<readOffset) continue;
                if(line.rect.y>readOffset+area.height) break;
                Rect r=line.rect;
                r.y-=Round(readOffset);
                GUI.Label(r,line.text,line.style);
            }
            GUI.EndGroup();
            float bottom=y+height-46;
            Box(new Rect(x,bottom-7,width,1),Brass,0);
            if(Button(x,bottom,width*.33f,"Contents",size:16)) contents=true;
            Label(x+width*.33f,bottom,width*.34f,44,$"{current+1} / {chapters.Count}",15);
            bool last=current==chapters.Count-1 || readOffset>=limit;
            if(Button(x+width*.67f,bottom,width*.33f,last?"Top":"Next section",true,size:15))
                JumpToChapter(last?0:current+1);
        }

        static float ThumbHeight(Rect area,float limit) => Max(36,area.height*area.height/(limit+area.height));

        // A press on a card remains a possible scroll until release.
        bool ScrollInput(Rect area,float limit,ref float offset,Event e)
        {
            offset=Clamp(offset,0,limit);
            float grip=ThumbHeight(area,limit);
            float track=area.height-grip;
            var pos=e.mousePosition;
            if(e.type==EventType.ScrollWheel && area.Contains(pos))
            {
                offset=Clamp(offset+e.delta.y*22,0,limit);
                draggingList=draggingThumb=false;
                e.Use();
            }
            if(e.type==EventType.MouseDown && e.button==0 && area.Contains(pos))
            {
                draggingThumb=limit>0 && pos.x>area.xMax-20;
                draggingList=!draggingThumb;
                scrollStart=pos;
                scrolled=false;
                float relative=pos.y-area.y-grip/2;
                if(draggingThumb && Abs(relative-track*offset/limit)>grip/2)
                    offset=Clamp(relative*limit/track,0,limit);
                dragOffset=offset;
                e.Use();
            }
            if((e.type==EventType.MouseDrag || e.type==EventType.MouseUp) && (draggingThumb || draggingList))
            {
                bool released=e.type==EventType.MouseUp;
                scrolled|=draggingThumb || (pos-scrollStart).sqrMagnitude>36;
                if(scrolled)
                    offset=Clamp(dragOffset+(pos.y-scrollStart.y)*(draggingThumb?limit/track:-1),0,limit);
                if(released) draggingThumb=draggingList=false;
                e.Use();
                return released && !scrolled && area.Contains(pos);
            }
            return false;
        }

        void ScrollBar(Rect area,float limit,float offset)
        {
            if(limit<=0) return;
            float grip=ThumbHeight(area,limit);
            Box(new Rect(area.xMax-7,area.y,3,area.height),Walnut,0);
            Box(new Rect(area.xMax-10,area.y+(area.height-grip)*offset/limit,9,grip),Gold,4);
        }
    }
}
