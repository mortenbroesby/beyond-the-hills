using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // Hair and complexion in ResidentRig.Cast order.
        static readonly (int Hair,int Skin)[] YoungPalette={
            (0x6f311b,0xe59a71), // Marta
            (0xba8956,0xd78f66), // Liv
            (0x593320,0xbc7652), // Erik
            (0x38252a,0x975236), // Signe
            (0xafa398,0xe19a76), // Nils
            (0xbb672b,0xd28359), // Ida
            (0x82421e,0xc7835f), // Oskar
            (0x41231d,0xd89777), // Freja
            (0xe3aa52,0xc48559), // Astrid
            (0x582e20,0xc98e66), // Runa
            (0x705048,0xcf8655), // Surveyor
            (0x47241d,0x965b41), // Merchant
            (0x773c20,0xd78a58), // Tor
            (0xb7ae9d,0xb87750), // Ingrid
            (0xd27d38,0xe29b6e), // Leif
            (0x342421,0x865039), // Solveig
            (0xe8c085,0xd0885b), // Birk
            (0x402828,0x9f613d), // Alva
            (0x503425,0xe1a272), // Rune
        };

        // A shorter stride, rounder cheeks and larger head than the working cast.
        internal Mesh YoungNeighbour(int face,int template)
        {
            var wool=(face%5) switch
            {
                0 => Red, 1 => Dye(0x41858c), 2 => Ochre, 3 => Blue, _ => Dye(0x914853)
            };
            Color skin=Dye(YoungPalette[template].Skin), hair=Dye(YoungPalette[template].Hair);
            void Oval(float x,float y,float z,float w,float h,float d,Color dye,float lean=0) =>
                Nodule(new Vector3(x,y,z),new Vector3(w,h,d),dye,lean:lean);

            // Wool coat, knitted collar and brass toggles.
            Oval(0,.224f,0,.076f,.068f,.058f,Slate);
            Oval(0,.305f,0,.086f,.112f,.065f,wool);
            Oval(0,.236f,0,.088f,.024f,.062f,wool);
            Oval(0,.377f,0,.074f,.026f,.064f,Trim);
            for(int i=-1;i<=1;i++) Oval(0,.3f+.032f*i,-.063f,.012f,.005f,.006f,Gold);
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*.045f, z=side*.021f;
                Log(new Vector3(x,.083f,z),new Vector3(side*.04f,.213f,0),.035f,Slate,Slate);
                Log(new Vector3(x,.04f,z),new Vector3(x,.109f,z),.039f,Tar,Bark);
                Oval(x,.035f,z-.015f,.041f,.035f,.063f,Bark);
                Oval(side*.087f,.322f,0,.033f,.066f,.036f,wool,side*16);
                var elbow=new Vector3(side*.103f,.28f,0);
                var hand=new Vector3(side*.11f,side>0 ? .297f : .226f,side>0 ? -.081f : -.051f);
                Log(elbow,hand,.029f,wool,Trim);
                Nodule(hand,new Vector3(.026f,.026f,.028f),skin);
            }
            // Looking down towards the little windmill.
            Oval(0,.451f,-.009f,.071f,.081f,.073f,skin);
            Oval(0,.469f,.016f,.078f,.081f,.071f,hair);
            for(int side=-1;side<=1;side+=2)
            {
                Oval(side*.066f,.452f,-.008f,.012f,.017f,.012f,skin);
                Oval(side*.029f,.453f,-.075f,.006f,.009f,.006f,Tar);
                Oval(side*.037f,.435f,-.068f,.012f,.009f,.006f,Color.Lerp(skin,Red,.23f));
                Oval(side*.052f,.479f,-.045f,.017f,.032f,.018f,hair,side*11);
            }
            Oval(0,.439f,-.082f,.01f,.009f,.009f,skin);
            Oval(0,.418f,-.074f,.014f,.004f,.003f,Dye(0xb36249));
            Oval(.008f,.515f,0,.082f,.052f,.085f,wool,-12);
            Log(new Vector3(0,.482f,0),new Vector3(0,.5f,0),.085f,Trim,wool);
            Oval(.027f,.569f,.008f,.023f,.022f,.023f,Trim);
            Log(new Vector3(.108f,.25f,-.075f),new Vector3(.123f,.396f,-.11f),.006f,Pine,Heart);
            return Join("Child in wool");
        }

        internal Mesh Pinwheel()
        {
            for(int i=0;i<4;i++)
            {
                var turn=Quaternion.Euler(0,0,i*90);
                Board(turn*new Vector3(.012f,.037f,0),new Vector3(.036f,.065f,.007f),
                    i%2==0 ? Red : Trim,turn*Quaternion.Euler(0,23,-16));
            }
            Nodule(Vector3.back*.012f,Vector3.one*.013f,Gold);
            return Join("Toy windmill");
        }
    }

    public sealed partial class ValleyWorld
    {
        // The child's face is stable through roster changes. Figures have no colliders
        // or scheduler entries and a slot can be reused after a resident leaves.
        readonly Transform[] young=new Transform[Town.FaceSlots];
        Mesh pinwheel;
        Material indoorChild;
        long visibleChildren;

#if VALLEY_PROOF
        public Transform ChildFigure(int face) => (visibleChildren & (1L<<face))==0 ? null : young[face];
#endif

        Transform MakeChild(Child child)
        {
            string name=town.ChildName(child);
            int template=Town.Appearance(name).template;
            var body=Draw(name,Keep(new BuildingModel().YoungNeighbour(child.Face,template)),figureWood).transform;
            if(!pinwheel) pinwheel=Keep(new BuildingModel().Pinwheel());
            var wheel=Draw("Pinwheel",pinwheel,figureWood,body).transform;
            wheel.localPosition=new Vector3(.123f,.396f,-.123f);
            Shadow(body,.138f);
            return body;
        }

        bool FindPlaySpot(Site home,RoomVisit room,ref int seat,out Vector3 point,out Quaternion facing)
        {
            if(room==null)
            {
                // Stay within the front row, clear of the central door and loft stair.
                float side=seat%2==0 ? -1 : 1;
                // The two-wide turf cottage extends to the left. The longhouse
                // has two additional doors at ±1.5, so keep the last pair beyond them.
                float x=home.Kind switch
                {
                    Kind.Cottage => seat==0 ? -.59f : -1.03f,
                    Kind.Longhouse => side*(seat>=4 ? 2.11f : seat<2 ? .56f : .95f),
                    Kind.FamilyCottage => side*(seat<2 ? .62f : 1.06f),
                    _ => side*(.52f+.33f*(seat/2))
                };
                var rotation=FacingRotation(home.Facing);
                var offset=rotation*new Vector3(x,0,.1f);
                point=Ground(home.GateX+offset.x,home.GateZ-offset.z);
                facing=rotation*Quaternion.Euler(0,x<0 ? -17 : 17,0);
                seat++;
                return true;
            }
            // Place siblings side by side near the centre, leaving doorways,
            // furniture and the visitor's actual and intended positions clear.
            while(seat<room.Cells)
            {
                int cell=(room.Cells/2+seat++)%room.Cells;
                if(!room.Open(cell) || room.IsDoor(cell) || cell==room.Feet) continue;
                point=RoomPoint(cell);
                if((roomWalker.localPosition-point).sqrMagnitude<=.16f) continue;
                facing=Quaternion.Euler(0,point.x<=0 ? -17 : 17,0);
                return true;
            }
            point=default;
            facing=default;
            return false;
        }

        void ShowChildren(RoomVisit room=null,bool arranging=false)
        {
            if(town.Children.Count==0 && visibleChildren==0) return;
            long shown=0;
            bool available=room==null ? town.Hour>=7 && (town.Hour<20 || Serving) :
                !arranging && room.Level==0 && room.House.IsHome;
            if(available && town.Children.Count>0)
            {
                // Use the home's own membership mask. Children without a bed have no doorstep.
                foreach(var home in town.Sites)
                {
                    if(home.HomeBeds==0 || room!=null && room.House!=home) continue;
                    int seat=0;
                    foreach(var child in town.Children)
                    {
                        int face=child.Face;
                        long bit=1L<<face;
                        if((home.ResidentFaces & bit)==0) continue;
                        if(!FindPlaySpot(home,room,ref seat,out var point,out var facing)) break;
                        if(room==null && Serving && MealAge(face)>=ServingTicks) continue;
                        var body=young[face] ??= MakeChild(child);
                        var parent=room==null ? transform : interior;
                        if(body.parent!=parent)
                        {
                            body.SetParent(parent,false);
                            // Only the outdoor material receives the valley's moonlight.
                            if(!indoorChild) indoorChild=Keep(new Material(figureWood.shader));
                            var light=room==null ? figureWood : indoorChild;
                            body.GetComponent<MeshRenderer>().sharedMaterial=light;
                            body.GetChild(0).GetComponent<MeshRenderer>().sharedMaterial=light;
                        }
                        body.localPosition=point;
                        body.localRotation=facing;
                        body.localScale=Vector3.one*((room==null ? 1 : 1/CutawayUnit)*(.92f+.067f*child.Nights));
                        ChildSupper(child,body,room);
                        float spin=clock*138+face*47;
                        body.GetChild(0).localRotation=Quaternion.Euler(0,0,spin+24*Sin(clock*3+face));
                        if(!body.gameObject.activeSelf) body.gameObject.SetActive(true);
                        shown|=bit;
                    }
                }
            }
            long hide=visibleChildren & ~shown;
            for(int i=0;hide!=0;i++,hide>>=1)
                if((hide & 1)!=0) young[i].gameObject.SetActive(false);
            visibleChildren=shown;
        }
    }
}
