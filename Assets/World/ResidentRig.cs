using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    // One mesh in a boot-centred frame. +Z is the resident's gaze, +Y is up.
    internal sealed partial class ResidentRig
    {
        // Procedural arm targets for the traveller and the fitted villagers.
        enum Bone { LArm, LSleeve, LHand, RArm, RSleeve, RHand, Count }
#if VALLEY_PROOF
        internal float AnkleZ(int side) => fitted.World[44-18*side].m23*stature;
        // Wrist indices follow the fitted arm layout in VillageMotion.
        internal Vector3 GripAxis(int side) => fitted.World[30-18*side].MultiplyVector(Vector3.forward).normalized;
        internal Vector3 Palm(int side) => joints[Arm(side)+2].MultiplyPoint3x4(Vector3.zero)*stature;
#endif
        static int Arm(int side) => (int)(side==0 ? Bone.LArm : Bone.RArm);
        readonly Matrix4x4[] joints=new Matrix4x4[(int)Bone.Count];
        readonly Vector3[] rest;
        readonly Vector3[] posed;
        internal readonly Mesh Skin;
        internal enum Hold { Ordinary, Axe, Builder, Saw, Trout, Cart, Timber, Rack, Stud, Feed, Winch, Flint, Rod, Spear, Smith, Plane, Seated, Bind, Roll, Supper, Joiner }
        internal Quaternion LoadRotation {get; private set;}
        (float cycle,float weight,Good cargo,float strike,float tend,float lift,float run,Hold hold,Vector3 feed,float? pitch,(float seconds,float amount) idle,float smile)? previous;
        internal Vector3 Belt {get; private set;}
        internal Vector3 ToolGrip {get; private set;}
        internal Vector3 Grip {get; private set;}

        readonly Traveller traveller;
        readonly Fitted fitted;
        readonly float stature, waist, shoulders;
        internal float Stature => stature;
        internal Vector3 ApronFit => new Vector3(1+.36f*(waist-1),1,1+.15f*(waist-1))*stature;
        // Face IDs are stable even after a departure changes the roster order.
        internal static readonly (string asset,float height,float waist,float shoulders)[] Cast={
            ("Marta",.95f,1,1), ("Liv",.958f,1.36f,1.11f), ("Erik",1.04f,1.17f,1.28f),
            ("Signe",1.046f,.92f,.98f), ("Nils",1.002f,1.36f,1.11f), ("Ida",.956f,1,1),
            ("Oskar",1.065f,.92f,.98f), ("Freja",1.01f,1.17f,1.28f), ("Astrid",.99f,1.36f,1.11f),
            ("Runa",1.02f,1,1),
            ("Surveyor",1.03f,.92f,.98f), ("Merchant",1,1.17f,1.28f),
            ("Tor",1.058f,1.17f,1.28f), ("Ingrid",1.034f,.92f,.98f), ("Leif",.961f,1,1),
            ("Solveig",1.02f,1.17f,1.28f), ("Birk",.981f,1.36f,1.11f),
            ("Alva",.973f,1,1), ("Rune",1.05f,.92f,.98f)
        };
        static Color Tint(int rgb) => new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);

        internal const string EddaModel="Dagny";

        internal static (int template,int variant) Appearance(int face,string name) =>
            Town.ResidentFace(face) || face>=Cast.Length ? Town.Appearance(name) : (face,0);

        internal ResidentRig(int face,string name,SkinnedMeshRenderer walker=null)
        {
            // A slot follows the person through work and housing. Their name
            // determines the same template in the square, at home and at work.
            var (template,variant)=Appearance(face,name);
            var design=Cast[template];
            stature=design.height*HeightFactor[variant];
            waist=design.waist;
            shoulders=design.shoulders;
            if(face==Worker.HeroFace)
            {
                traveller=new Traveller();
                Skin=traveller.Skin;
                return;
            }
            fitted=new Fitted();
            var weights=ReadSkin(design.asset,variant,fitted,out var points,out var colours,out var indices);
            Skin=new Mesh {name=name};
            if(!walker) Skin.MarkDynamic();
            Skin.SetVertices(points);
            Skin.SetColors(colours);
            Skin.SetUVs(0,fitted.UV);
            Skin.SetTriangles(indices,0);
            if(walker) bones=BindWalker(walker,weights);
            else
            {
                rest=points;
                blends=weights;
                posed=new Vector3[points.Length];
            }
        }

        void Limb(int bone,Vector3 start,Vector3 end) => joints[bone]=Segment(start,end);

        internal static Quaternion AxeRotation(float strike) =>
            Quaternion.Euler(Lerp(-18,115,strike),Lerp(8,-32,strike),0);

        internal void Pose(float cycle,float weight,Good cargo,float strike,float tend=0,float lift=0,float run=0,Hold hold=Hold.Ordinary,Vector3 feed=default,float? pitch=null,(float seconds,float amount) idle=default,float smile=0)
        {
            run*=weight;
            var pose=(cycle,weight,cargo,strike,tend,lift,run,hold,feed,pitch,idle,smile);
            if(previous==pose) return;
            previous=pose;
            bool loaded=cargo!=Good.None;
            float wave=Sin(2*PI*cycle)*weight;
            // A saw stroke comes from the elbow. Keep the bracing shoulder
            // over the work instead of dipping the whole body on every push.
            bool sawing=hold==Hold.Saw;
            bool planing=hold==Hold.Plane;
            float drive=planing ? (.45f+.49f*strike)*lift : sawing ? (.43f+.31f*strike)*lift : strike;
            float rise=-.017f*Cos(4*PI*cycle-1)*weight-(loaded ? .014f : 0)-drive*.035f;
            bool building=planing || hold is Hold.Builder or Hold.Saw;
            bool rack=hold==Hold.Rack;
            bool stud=hold==Hold.Stud;
            bool cradle=rack || stud || hold is Hold.Trout or Hold.Timber;
            bool trout=hold==Hold.Trout && traveller!=null;
            bool flint=hold==Hold.Flint;
            bool spear=hold==Hold.Spear;
            float brace=building ? lift : flint ? .52f*lift : 0;
            bool handling=rack || stud || hold==Hold.Timber && feed.z>0;
            float settle=cradle ? weight*Sin(4*PI*cycle-1.6f) : 0;
            // The upper rack rows are already at chest height. Reach with
            // the hands without dropping the hips below a high load.
            float bend=handling ? tend*SmoothStep(1,0,InverseLerp(.39f,.72f,feed.y)) : tend;
            var shift=new Vector3(.018f*wave-.023f*brace,rise-.166f*bend-.032f*brace,-.046f*bend-.025f*brace);
            // Lead with the left shoulder and transfer weight over the board.
            if(planing) shift.z+=(.042f+.115f*strike)*lift;
            else if(sawing) shift.z+=(strike-.5f)*.075f*lift;
            else if(hold==Hold.Builder)
            {
                // Let the hips follow the blow while the left palm takes the load.
                shift+=new Vector3(.03f*strike,-.023f*strike*strike,.061f*strike)*lift;
            }
            // A low stack needs a squat. Keep the boots planted and use
            // less knee and hip travel for the higher rack and infeed.
            if(handling) shift.y-=Max(0,.35f-feed.y)*.53f*tend;
            var pivot=Vector3.up*.55f;
            var torso=Matrix4x4.Translate(pivot+shift)*Matrix4x4.Rotate(
                Quaternion.Euler((cradle ? 2 : loaded ? 7 : 0)+run*10+drive*16+46*bend+brace*10,
                    planing ? 17*lift : loaded ? wave*3 : wave*8+brace*(18-24*drive),brace*4-wave*(cradle ? 3 : 0)))*Matrix4x4.Translate(-pivot);
            var handle=shift+new Vector3(0,.64f-.17f*tend,.245f+.144f*tend);
            LoadRotation=cradle ? Quaternion.Euler(2*settle,5*wave,2*wave+(hold==Hold.Trout ? -6 : -4)) : Quaternion.identity;
            if(trout)
            {
                // Tilt the flank toward the camera above, keeping the catch against the apron.
                handle=torso.MultiplyPoint3x4(new Vector3(0,.678f+.006f*settle,.168f));
                LoadRotation=torso.rotation*Quaternion.Euler(-16,-4,-6);
            }
            else if(cradle) handle+=new Vector3(-wave*.014f,.04f+.012f*settle,.012f);
            // Turn clear of the row and shift both hands to the near end
            // before pushing the log home. Pickup reverses the same stroke.
            float turn=rack ? SmoothStep(0,1,InverseLerp(.08f,.64f,tend)) : 0;
            if(rack)
            {
                // Keep contact through the frame where stock changes hands.
                float reach=Min(1,tend/.84f);
                float push=SmoothStep(0,1,InverseLerp(.64f,1,reach));
                var aligned=new Vector3(0,feed.y+.08f,.37f);
                handle=Vector3.Lerp(handle,Vector3.Lerp(aligned,feed,push)/stature,reach);
                LoadRotation=Quaternion.Slerp(LoadRotation,Quaternion.Euler(0,-90,0),turn);
            }
            else if(handling)
            {
                handle=Vector3.Lerp(handle,feed/stature,tend);
                LoadRotation=stud ? Quaternion.Euler(0,0,90*lift) : Quaternion.Slerp(LoadRotation,Quaternion.identity,tend);
            }
            Grip=handle*stature;
            Belt=torso.MultiplyPoint3x4(new Vector3(.078f*waist,.569f,0))*stature;
            for(int side=0;side<2;side++)
            {
                float s=side==0 ? -1 : 1;
                int arm=Arm(side);
                float phase=Repeat(cycle+side*.5f,1);
                var step=ValleyWorld.WalkingRig.Foot(phase)*weight;
                var shoulder=torso.MultiplyPoint3x4(Shoulder(s));
                var hand=cargo==Good.Bread ? handle+new Vector3(s*.127f,-.087f,.015f)
                    : loaded ? handle+new Vector3(s*.17f,cargo==Good.Plank ? -.065f : -.098f,.021f)
                    : shoulder+new Vector3(s*(.026f+(waist-1)*.056f),-.337f+strike*.17f,.032f-step.x*.87f+strike*.24f);
                // Both palms follow the same rigid object, even on smaller villagers.
                if(cradle)
                {
                    var support=hold==Hold.Trout ? new Vector3(s*.105f,s<0 ? -.059f : -.038f,0)
                        : new Vector3(s*.174f,cargo==Good.Plank ? -.056f : -.098f,0);
                    if(trout) support=new Vector3(s*.088f,s<0 ? -.067f : -.05f,-.009f);
                    if(stud) support=Vector3.Lerp(new Vector3(s*.174f,-.048f,-.083f),
                        new Vector3(s*.148f,-s*.05f,-.098f),lift);
                    if(rack) support=Vector3.Lerp(support,new Vector3(-.30f,-.068f,-s*.065f),turn);
                    if(handling) support.y=Max(support.y,.022f-feed.y);
                    var contact=handle+LoadRotation*support/stature;
                    hand=handling && !loaded ? Vector3.Lerp(hand,contact,tend) : contact;
                }
                bool winding=hold==Hold.Winch && side==1;
                if(winding) hand=feed/stature;
                if(hold==Hold.Seated) hand=new Vector3(s*.078f,.54f,.17f)/stature;
                if(hold==Hold.Feed) hand=(feed+Vector3.right*(s*.114f))/stature;
                if(hold==Hold.Cart)
                {
                    var rail=new Vector3(s*.17f,.54f,.239f);
                    hand=Vector3.Lerp(rail,feed+Vector3.right*(s*.126f),tend)/stature;
                }
                if(!loaded && !handling)
                    hand=Vector3.Lerp(hand,side==0 ? new Vector3(-.174f,.296f,.195f) :
                        new Vector3(.084f,.166f,.337f),tend);
                if(flint && side==0)
                    hand=Vector3.Lerp(hand,new Vector3(-.2f,.52f-.09f*strike,.19f-.12f*strike),lift);
                if(planing)
                    hand=Vector3.Lerp(hand,feed+new Vector3(0,.069f,-s*.064f),lift);
                else if(building && side==0)
                    hand=Vector3.Lerp(hand,new Vector3(sawing ? -.112f : -.147f,.455f,.371f),brace);
                if(hold==Hold.Axe)
                {
                    // Both hands share one haft. At impact the cutting edge
                    // meets the near face regardless of the cutter's stature.
                    ToolGrip=Vector3.Lerp(new Vector3(.136f,.946f,.12f)*stature,new Vector3(.083f,.535f,.244f),strike)
                        +Vector3.forward*(.102f*Sin(PI*strike));
                    hand=(ToolGrip+AxeRotation(strike)*(Vector3.up*(side==0 ? .112f : 0)))/stature;
                }
                else if(spear && side==1)
                {
                    // Keep the butt outside the hip. Extend from a bent elbow and
                    // let the shoulder carry the last part of the lunge.
                    var ready=new Vector3(.067f,-.163f,.114f);
                    var point=new Vector3(.042f,-.063f,.258f);
                    var block=new Vector3(.037f,-.073f,.192f);
                    hand=shoulder+Vector3.Lerp(Vector3.Lerp(ready,point,strike),block,lift);
                    ToolGrip=hand*stature;
                    LoadRotation=Quaternion.Slerp(Quaternion.Euler(Lerp(-25,-3,strike),-6,0),
                        Quaternion.Euler(-28,-83,0),lift);
                }
                else if(side==1 && !stud && !planing)
                {
                    var raised=shoulder+new Vector3(.085f,.21f,.197f);
                    var impact=shoulder+new Vector3(.042f,-.21f,.311f);
                    if(building)
                    {
                        // Sweep out in an arc and land the face on the peg at 90 degrees.
                        raised=shoulder+new Vector3(.082f,.135f,.116f);
                        impact=new Vector3(.138f,.438f,.442f)+new Vector3(0,.063f,-.172f)/stature;
                    }
                    if(flint)
                    {
                        raised=shoulder+new Vector3(.054f,.211f,.18f);
                        impact=new Vector3(.107f,.57f,.333f);
                    }
                    var arc=Vector3.Lerp(raised,impact,strike);
                    if(flint) arc+=new Vector3(.015f,.046f,.09f)*Sin(PI*strike);
                    if(sawing)
                    {
                        // Leave the wooden guard short of the near edge even
                        // for short builders. The saw itself has a fixed length.
                        float travel=Lerp(.012f,.31f-.114f/stature,strike);
                        arc=new Vector3(.235f,.418f+.092f/stature,travel);
                    }
                    else if(building) arc+=new Vector3(.021f,.034f,.064f)*Sin(PI*strike);
                    hand=Vector3.Lerp(hand,arc,lift);
                    ToolGrip=hand*stature;
                }
                if(hold==Hold.Supper) hand=new Vector3(s*feed.x,feed.y,feed.z);
                if(hold==Hold.Roll) hand=(feed+Vector3.right*(s*.237f))/stature;
                if(hold==Hold.Bind)
                    hand=new Vector3(s*feed.x,feed.y-.05f,feed.z+s*.043f)/stature;
                if(hold is Hold.Smith or Hold.Joiner)
                    hand=(feed+Vector3.right*(s*(hold==Hold.Joiner ? .064f : .054f)))/stature;
                var elbow=(shoulder+hand)*.5f+new Vector3(s*.022f,loaded ? -.071f : 0,loaded ? -.09f : -.069f);
                if(winding || cradle || building || flint || hold==Hold.Axe || (spear && side==1) || hold is Hold.Cart or Hold.Roll or Hold.Supper or Hold.Bind or Hold.Feed or Hold.Smith or Hold.Joiner or Hold.Seated)
                {
                    var span=hand-shoulder;
                    var pole=Vector3.ProjectOnPlane(new Vector3(s*.63f,-1,-.72f),span).normalized;
                    if(trout || spear)
                    {
                        // Runa's upper arm and wrist are shorter than the common load rig.
                        const float upper=.125f, lower=.15f;
                        float along=(span.sqrMagnitude+upper*upper-lower*lower)/(2*span.magnitude);
                        elbow=shoulder+span.normalized*along+pole*Sqrt(Max(0,upper*upper-along*along));
                    }
                    else elbow=(shoulder+hand)*.5f+pole*Sqrt(Max(.0004f,.21f*.21f-span.sqrMagnitude*.25f));
                }
                Limb(arm,shoulder,elbow);
                Limb(arm+1,elbow,hand);
                joints[arm+2]=Matrix4x4.Translate(hand);
            }
            bool working=loaded || strike>0 || tend>0 || lift>0 || hold!=Hold.Ordinary;
            if(traveller!=null)
            {
                // Locomotion already includes weight shift, shoulder rotation and forward lean.
                traveller.Pose(cycle,weight,working ? torso : Matrix4x4.identity,joints,
                    loaded,strike,tend,lift,stature,weight>0 ? run/weight : 0,hold,smile,hold==Hold.Seated ? feed.y : 0);
                return;
            }
            fitted.Pose(cycle,weight,run,working,torso,joints,loaded || cradle || hold is Hold.Roll or Hold.Supper or Hold.Bind or Hold.Feed or Hold.Winch,pitch,working ? default : idle,hold==Hold.Smith ? lift/stature : -1,planing);
            if(hold==Hold.Seated) fitted.Sit();
            if(!working && idle.amount>0 && weight<1) Settle(idle.seconds,idle.amount*(1-weight));
            ApplySkin();
        }
    }
}
