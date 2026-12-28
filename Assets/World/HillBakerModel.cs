using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        static readonly Color MossSkin=Dye(0xaaa062), EarthSkin=Dye(0x827749), Flax=Dye(0xf4ddaf),
            BrickShirt=Dye(0xa34b36), CoalHair=Dye(0x484148), BerryCheek=Dye(0xbc925f);

        // A tapered curl, with a continuous frame along the bend. Also used for
        // tusks, seams and the fingers wrapped around the peel.
        void Curl(Vector3 a,Vector3 b,Vector3 c,float start,float middle,float end,Color tone)
        {
            const int rings=6,sides=8;
            var u=Vector3.Cross((b-a).normalized,Abs((b-a).normalized.y)>.9f ? Vector3.right : Vector3.up).normalized;
            for(int j=0;j<=rings;j++)
            {
                float t=j/(float)rings;
                var p=Vector3.Lerp(a,b,t);
                var q=Vector3.Lerp(b,c,t);
                var axis=(q-p).normalized;
                var v=Vector3.Cross(axis,u).normalized;
                u=Vector3.Cross(v,axis);
                var centre=Vector3.Lerp(p,q,t);
                float r=Lerp(start,end,t)+4*t*(1-t)*(middle-(start+end)*.5f);
                int first=vertices.Count;
                for(int i=0;i<sides;i++)
                {
                    float angle=2*PI*i/sides;
                    var normal=u*Cos(angle)+v*Sin(angle);
                    vertices.Add(centre+normal*r);
                    colours.Add(tone*(.92f+normal.y*.08f));
                    if(j==0) continue;
                    int x=first+i,y=first+(i+1)%sides;
                    triangles.Add(x-sides); triangles.Add(y-sides); triangles.Add(x);
                    triangles.Add(x); triangles.Add(y-sides); triangles.Add(y);
                }
            }
        }

        void Round(float x,float y,float z,float w,float h,float d,Color tint,float lean=0)
            => Nodule(new(x,y,z),new(w,h,d),tint,lean:lean);

        // Local origin is the neck pivot. The baker looks down -Z.
        internal Mesh BakerFace()
        {
            var smile=Dye(0x4c3021);
            Round(0,.038f,0,.224f,.23f,.201f,MossSkin);
            Round(0,-.076f,-.062f,.196f,.159f,.17f,MossSkin);
            Round(0,-.113f,-.15f,.144f,.111f,.123f,Dye(0xb9ae73));
            Round(0,-.028f,-.168f,.144f,.087f,.105f,MossSkin);
            Round(0,.009f,.088f,.244f,.263f,.201f,CoalHair);
            for(int s=-1;s<=1;s+=2)
            {
                float S(float x)=>s*x;
                // Drooped ears with a rolled helix and russet hollow.
                Round(S(.255f),-.007f,.009f,.073f,.157f,.054f,MossSkin,S(34));
                Round(S(.265f),-.016f,-.033f,.052f,.13f,.023f,Dye(0xb37b54),S(34));
                Curl(new(S(.174f),.083f,-.056f),new(S(.346f),.092f,-.068f),
                    new(S(.329f),-.124f,-.039f),.029f,.022f,.005f,MossSkin);
                Curl(new(S(.213f),.041f,-.062f),new(S(.282f),.015f,-.064f),
                    new(S(.288f),-.058f,-.061f),.008f,.012f,0,Dye(0xe4b581));
                Round(S(.133f),-.028f,-.143f,.084f,.067f,.077f,BerryCheek,S(19));
                Round(S(.11f),.04f,-.177f,.062f,.047f,.043f,EarthSkin);
                Round(S(.108f),.043f,-.196f,.046f,.035f,.038f,Ivory);
                Round(S(.101f),.043f,-.225f,.026f,.027f,.016f,Dye(0xdf8c20));
                Round(S(.1f),.044f,-.237f,.014f,.02f,.009f,Dye(0x291822));
                Round(S(.1f)-.005f,.053f,-.245f,.005f,.005f,.004f,Color.white);
                Curl(new(S(.061f),.058f,-.211f),new(S(.108f),.104f,-.252f),
                    new(S(.162f),.044f,-.201f),.009f,.012f,.004f,EarthSkin);
                Curl(new(S(.025f),.101f,-.174f),new(S(.094f),.182f,-.228f),
                    new(S(.198f),.039f,-.111f),.034f,.046f,.013f,MossSkin);
                Curl(new(S(.037f),.102f,-.206f),new(S(.091f),.15f,-.244f),
                    new(S(.19f),.053f,-.141f),.01f,.028f,.003f,CoalHair);
                Curl(new(S(.059f),.123f,-.213f),new(S(.1f),.151f,-.239f),
                    new(S(.165f),.079f,-.179f),.002f,.008f,0,Ash);
                Curl(new(S(-.003f),-.095f,-.275f),new(S(.104f),-.101f,-.27f),
                    new(S(.154f),-.006f,-.216f),.009f,.01f,.004f,smile);
                Curl(new(S(.108f),-.084f,-.243f),new(S(.125f),-.058f,-.26f),
                    new(S(.117f),-.008f,-.242f),.015f,.018f,0,Ivory);
                // Layered waves follow the scalp, leaving the full ear exposed.
                for(int i=0;i<5;i++)
                {
                    float step=i*.057f;
                    var hair=Weather(CoalHair);
                    Curl(new(S(.013f),.224f,-.134f+step),new(S(.181f),.297f,-.106f+step),
                        new(S(.235f),.074f,-.039f+step),.032f,.066f,.007f,hair);
                    Curl(new(S(.158f),.218f,.044f+step*.5f),new(S(.258f-step*.39f),.07f,.16f+step*.55f),
                        new(S(.276f-step*.72f),-.183f,.236f+step*.37f),.033f,.065f,0,hair);
                }
            }
            Curl(new(-.094f,.197f,-.081f),new(.028f,.369f,-.146f),new(.053f,.224f,.176f),.046f,.073f,.027f,CoalHair);
            for(int i=-2;i<=2;i++)
            {
                float x=.066f*i;
                Curl(new(x-.051f,.18f,-.095f),new(x+.083f,.319f-Abs(x)*.55f,-.199f),
                    new(x+.094f,.214f,-.054f),.014f,.027f,.009f,Weather(Dye(0x675e66)));
            }
            Round(0,.069f,-.195f,.062f,.107f,.065f,Dye(0xb3a074));
            Round(0,.011f,-.27f,.09f,.074f,.09f,Dye(0x8e8490));
            for(int s=-1;s<=1;s+=2)
            {
                Round(.061f*s,-.006f,-.263f,.048f,.041f,.058f,Dye(0x9a8b8b));
                Round(.062f*s,-.027f,-.308f,.017f,.012f,.014f,smile);
            }
            return Join("Hill baker · amber eyes and swept hair");
        }

        internal Mesh BakerCoat()
        {
            var wool=Dye(0x67463b);
            for(int s=-1;s<=1;s+=2)
            {
                float x=.145f*s;
                Round(x,.32f,0,.132f,.25f,.148f,wool);
                Round(x,.167f,.013f,.122f,.065f,.138f,Tar);
                Round(x,.076f,-.046f,.128f,.079f,.193f,MossSkin);
                for(int i=0;i<4;i++)
                    Round(x+s*(i*.061f-.086f),.043f,-.214f+i*.014f,.043f-i*.003f,.042f,.067f,MossSkin);
                Board(new(x,.278f,-.141f),new(.112f,.086f,.014f),Slate,Quaternion.Euler(0,0,9*s));
            }
            Round(0,1.055f,-.017f,.201f,.156f,.187f,MossSkin);
            // Turned hem and apron share a fitted pattern. The front panel
            // widens at the waist, then falls straight past the knees.
            var pattern=new (float y,float width,float depth,int halfBib)[]{
                (.323f,.341f,.309f,4),(.392f,.352f,.314f,4),(.638f,.341f,.333f,4),
                (.714f,.349f,.332f,4),(.735f,.353f,.326f,3),(.945f,.353f,.29f,2),
                (1.016f,.325f,.25f,2),(1.095f,.305f,.219f,-1),(1.158f,.21f,.171f,-1),
                (1.199f,.147f,.126f,-1)};
            const int steps=36;
            for(int j=0;j<pattern.Length;j++)
            {
                var (y,width,depth,halfBib)=pattern[j];
                int first=vertices.Count;
                for(int i=-steps/2;i<=steps/2;i++)
                {
                    float angle=i*2*PI/steps;
                    float fold=.007f*Cos(angle*13);
                    vertices.Add(new Vector3((width+fold)*Sin(angle),y,-(depth+fold)*Cos(angle)));
                    colours.Add(Abs(i)<=halfBib ? Flax : BrickShirt);
                    if(j==0 || i==-steps/2) continue;
                    int n=vertices.Count-1;
                    triangles.Add(n-steps-2); triangles.Add(n-1); triangles.Add(n);
                    triangles.Add(n-steps-2); triangles.Add(n); triangles.Add(n-steps-1);
                }
            }
            for(int i=0;i<steps;i++)
            {
                float angle=i*2*PI/steps;
                Vector3 Belt(float a)=>new(.36f*Sin(a),.705f,-.342f*Cos(a));
                Log(Belt(angle),Belt(angle+2*PI/steps),.021f,Flax,Flax);
            }
            for(int s=-1;s<=1;s+=2)
            {
                Curl(new(s*.119f,.95f,-.286f),new(s*.17f,1.298f,-.205f),new(s*.18f,1.183f,.04f),
                    .029f,.031f,.019f,Flax);
                Round(.113f*s,.955f,-.285f,.028f,.028f,.014f,Ochre);
            }
            Block(-.034f,.539f,-.328f,.172f,.121f,.032f,Dye(0xddbd92));
            Block(-.034f,.599f,-.347f,.179f,.016f,.012f,Flax);
            Block(.11f,.428f,-.31f,.104f,.095f,.027f,Dye(0x667684));
            for(int i=-2;i<=2;i++)
                for(int s=-1;s<=1;s+=2) Block(.11f+i*.02f,.428f+s*.045f,-.325f,.007f,.019f,.007f,Flax);
            Round(0,.697f,.344f,.066f,.048f,.053f,Flax);
            for(int s=-1;s<=1;s+=2)
                Curl(new(0,.697f,.336f),new(.199f*s,.818f,.397f),new(.054f*s,.619f,.348f),.018f,.027f,.009f,Flax);
            return Join("Hill baker · patched linen apron");
        }
    }
}
