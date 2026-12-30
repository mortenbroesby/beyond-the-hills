using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Texture2D valleyScenes, valleyItems;

        Texture2D planningBooks;
        enum BookScene { Study, Build, Village, People }

        void BookHeading(Rect area,BookScene scene,string title,string subtitle=null)
        {
            planningBooks??=Illustration("PlanningBooks",t=>planningBooks=t);
            // Extend only the quiet middle of the painting across wider books.
            float side=planningBooks.width;
            float edge=Min(area.height*2,Floor(area.width*.31f));
            float height=Min(.236f,area.height*.39f/edge);
            float top=((int)scene+.5f)*.25f-height/2;
            void Strip(float left,float width,float start,float span) =>
                Sprite(new Rect(left,area.y,width,area.height),planningBooks,
                    new Rect(start*side,top*side,span*side,height*side));
            Strip(area.x,edge,0,.39f);
            Strip(area.x+edge,area.width-2*edge,.39f,.22f);
            Strip(area.xMax-edge,edge,.61f,.39f);
            float textWidth=Min(area.width-84,Max(128,title.Length*11+24));
            float x=area.center.x-textWidth/2;
            Box(new Rect(x,area.y,textWidth,area.height),new Color32(10,25,42,210),12);
            float line=subtitle==null ? area.height : 30;
            if(subtitle!=null) area.y+=(area.height-line-23)/2;
            Label(x,area.y,textWidth,line,title,22,true,Cream,titleFont);
            if(subtitle!=null) Label(x,area.y+line-2,textWidth,23,subtitle,16,true,Gold);
        }

        enum Vista { Smith, Fire, Meadow, Inn }

        // Four painted strips. Crop the centre to fit, keeping adjacent strips out of the mip edges.
        void Panorama(Vista scene,Rect area)
        {
            if(!valleyScenes) valleyScenes=Resources.Load<Texture2D>("ValleyScenes");
            float side=valleyScenes.width;
            float scale=Min(side/area.width,side*.238f/area.height);
            float w=area.width*scale,h=area.height*scale;
            Sprite(area,valleyScenes,new Rect((side-w)/2,((int)scene+.5f)*side/4-h/2,w,h));
        }

        // Each row has three tiers and an illustration for a meal or memory.
        void ValleyItem(int row,int column,float x,float y,float size)
        {
            if(!valleyItems) valleyItems=Resources.Load<Texture2D>("ValleyItems");
            float cell=valleyItems.width/4f;
            Sprite(new Rect(x,y,size,size),valleyItems,new Rect(column*cell+1,row*cell+1,cell-2,cell-2));
        }
    }
}
