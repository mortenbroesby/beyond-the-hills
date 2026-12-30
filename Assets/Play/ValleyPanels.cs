using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Texture2D valleyScenes, valleyItems;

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
