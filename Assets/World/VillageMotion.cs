using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class ResidentRig
    {
        // Tools/Runa/cast.mjs writes one shared set of local rotations in Runa's
        // bone order. A resident supplies the limb lengths, mesh and bind pose.
        sealed partial class Fitted
        {
            static Vector3 Point(BinaryReader input) =>
                new Vector3(input.ReadInt16(),input.ReadInt16(),input.ReadInt16())*.0001f;

            static readonly int[] Parent;
            static readonly int Frames;
            static readonly Quaternion[,] Rotation;
            static readonly Vector3[] Root;

            static Fitted()
            {
                using var input=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("VillageMotion").bytes));
                Frames=input.ReadInt16();
                Parent=new int[input.ReadInt16()];
                for(int i=0;i<Parent.Length;i++) Parent[i]=input.ReadInt16();
                Root=new Vector3[Frames*3];
                Rotation=new Quaternion[Root.Length,Parent.Length];
                for(int f=0;f<Root.Length;f++)
                {
                    Root[f]=Point(input);
                    for(int i=0;i<Parent.Length;i++)
                        Rotation[f,i]=new Quaternion(input.ReadInt16(),input.ReadInt16(),
                            input.ReadInt16(),input.ReadInt16()).normalized;
                }
            }

            internal readonly Matrix4x4[] World=new Matrix4x4[Parent.Length];
            internal readonly Matrix4x4[] Inverse=new Matrix4x4[Parent.Length];
            readonly Vector3[] bind=new Vector3[Parent.Length];
            internal int Tile;
            internal Vector4[] UV;

            internal void ReadBind(BinaryReader input,int count)
            {
                Tile=input.ReadInt32();
                UV=new Vector4[count];
                for(int i=0;i<bind.Length;i++)
                {
                    bind[i]=Point(input);
                    Inverse[i]=Matrix4x4.Translate(-bind[i]);
                }
            }

            internal void Pose(float cycle,float weight,float run,bool work,Matrix4x4 torso,Matrix4x4[] targets,bool carry,float? pitch)
            {
                float frame=Repeat(cycle,1)*Frames;
                int a=FloorToInt(frame)%Frames,b=(a+1)%Frames;
                float t=frame-Floor(frame);
                float pace=weight>0 ? run/weight : 0;
                int fastA=2*Frames+(a+Frames/2)%Frames,fastB=2*Frames+(b+Frames/2)%Frames;
                var root=Vector3.Lerp(Root[a+Frames],Root[b+Frames],t);
                if(run>0) root=Vector3.Lerp(root,Vector3.Lerp(Root[fastA],Root[fastB],t),pace);
                root=Vector3.Lerp(Vector3.Lerp(Root[a],Root[b],t),root,weight);
                for(int i=0;i<World.Length;i++)
                {
                    var q=Quaternion.Lerp(Rotation[a+Frames,i],Rotation[b+Frames,i],t);
                    if(run>0) q=Quaternion.Lerp(q,Quaternion.Lerp(Rotation[fastA,i],Rotation[fastB,i],t),pace);
                    if(weight<1) q=Quaternion.Lerp(Quaternion.Lerp(Rotation[a,i],Rotation[b,i],t),q,weight);
                    int parent=Parent[i];
                    World[i]=parent<0 ? Matrix4x4.TRS(root,q,Vector3.one)
                        : World[parent]*Matrix4x4.TRS(bind[i]-bind[parent],q,Vector3.one);
                }
                if(!work) return;

                // Work targets are in the same boot-centred frame as tools and
                // loads. Keep the walking feet, but bend the knees under the hips.
                for(int i=0;i<10;i++) World[i]=torso*Matrix4x4.Translate(bind[i]);
#if VALLEY_PROOF || WORKER_PROFILE
                Aim();
#endif
                for(int side=0;side<2;side++)
                {
                    int arm=28-18*side,leg=arm+14;
                    int target=Arm(side);
                    float sign=side==0 ? -1 : 1;
                    var hip=torso.MultiplyPoint3x4(bind[leg]);
                    Vector3 ankle=World[leg+2].GetColumn(3);
                    var axis=ankle-hip;
                    var bend=Vector3.ProjectOnPlane(Vector3.forward,axis).normalized;
                    float length=Vector3.Distance(bind[leg],bind[leg+2]);
                    var knee=(hip+ankle)*.5f+bend*(.5f*Sqrt(Max(.0004f,length*length-axis.sqrMagnitude)));
                    Leg(leg,hip,knee);
                    Leg(leg+1,knee,ankle);

                    var shoulder=torso.MultiplyPoint3x4(bind[arm]);
                    Vector3 elbow=targets[target+1].GetColumn(3),grip=targets[target+2].GetColumn(3);
                    var outward=Vector3.right*sign;
                    var down=Quaternion.FromToRotation(outward,Vector3.down);
                    var lower=Quaternion.FromToRotation(Vector3.down,grip-elbow)*down;
                    int wrist=arm+2;
                    bool tool=side==1 && pitch.HasValue && !carry;
                    // Aim the thumb along the handle and bend the fingers around
                    // its centre. Open palms face up under a solid load.
                    var hand=tool ? Quaternion.LookRotation(Quaternion.Euler(pitch.Value,0,0)*Vector3.up,Vector3.right)
                        : carry ? Quaternion.FromToRotation(outward,Vector3.forward)*Quaternion.AngleAxis(180,outward) : lower;
                    var palm=(bind[arm+5]-bind[wrist])*(carry ? .87f : .72f);
                    if(tool) palm=new Vector3(.055f,-.027f,0);
#if VALLEY_PROOF || WORKER_PROFILE
                    if(Supporting)
                    {
                        // Rotate around the palm, aligning both hands to the tilted board.
                        hand=Board*Quaternion.Euler(9,0,0)*hand;
                        grip+=Board*Vector3.down*(FitReach ? supportDepth[side] : .011f);
                    }
                    if(Bracing && side==0)
                        hand=Quaternion.FromToRotation(outward,Vector3.forward);
                    ReachForBoard(side,outward,ref grip,ref hand,ref palm);
#endif
                    var at=grip-hand*palm;
                    var delta=Matrix4x4.TRS(at,hand,Vector3.one)*World[wrist].inverse;
                    for(int i=wrist;i<=arm+12;i++) World[i]=delta*World[i];
#if VALLEY_PROOF || WORKER_PROFILE
                    // Use the calibrated cup, independent of walking finger curls.
                    if(Supporting && FitReach)
                        for(int i=wrist+1;i<=arm+12;i++)
                            World[i]=World[wrist]*Matrix4x4.Translate(bind[i]-bind[wrist]);
#endif
                    if(tool)
                    {
                        for(int i=wrist+1;i<=wrist+8;i++)
                        {
                            int parent=Parent[i];
                            float curl=parent==wrist ? -68 : -80;
                            World[i]=World[parent]*Matrix4x4.TRS(bind[i]-bind[parent],
                                Quaternion.Euler(0,0,curl),Vector3.one);
                        }
                    }
#if VALLEY_PROOF || WORKER_PROFILE
                    if(FitReach && (Bracing || Supporting))
                    {
                        // Allow the shoulder girdle to follow the wrist by at most
                        // one tenth of the arm length. Never lengthen the bones.
                        var request=at-shoulder;
                        float lengthLimit=Vector3.Distance(bind[arm],bind[arm+1])+Vector3.Distance(bind[arm+1],bind[wrist]);
                        shoulder+=request.normalized*Clamp(request.magnitude-.975f*lengthLimit,0,.1f*lengthLimit);
                    }
                    bool solved=false;
                    SolveArms(side,shoulder,at,hand,ref solved);
                    if(solved) continue;
#endif
                    var span=at-shoulder;
                    float top=Vector3.Distance(bind[arm],bind[arm+1]);
                    float bottom=Vector3.Distance(bind[arm+1],bind[wrist]);
#if VALLEY_PROOF || WORKER_PROFILE
                    bool fixedLength=FitReach && (Bracing || Supporting);
                    if(fixedLength)
                    {
                        var clamped=shoulder+span.normalized*Clamp(span.magnitude,Abs(top-bottom)+.0001f,top+bottom);
                        var adjust=Matrix4x4.Translate(clamped-at);
                        for(int i=wrist;i<=arm+12;i++) World[i]=adjust*World[i];
                        at=clamped;
                        span=at-shoulder;
                    }
#endif
                    float reach=Max(.001f,span.magnitude);
                    float along=reach>top+bottom ? top/(top+bottom)*reach :
                        (reach*reach+top*top-bottom*bottom)/(2*reach);
                    var pole=Vector3.ProjectOnPlane(new Vector3(sign*.66f,-1,-.72f),span).normalized;
                    elbow=shoulder+span.normalized*along+pole*Sqrt(Max(.0005f,top*top-along*along));
#if VALLEY_PROOF || WORKER_PROFILE
                    if(fixedLength) elbow=shoulder+span.normalized*along+pole*Sqrt(Max(0,top*top-along*along));
#endif
                    var upper=Quaternion.FromToRotation(Vector3.down,elbow-shoulder)*down;
                    World[arm]=Matrix4x4.TRS(shoulder,upper,new Vector3(
                        Vector3.Distance(elbow,shoulder)/top,1,1));
                    World[arm+1]=Matrix4x4.TRS(elbow,Quaternion.FromToRotation(Vector3.down,at-elbow)*down,
                        new Vector3(Vector3.Distance(at,elbow)/Vector3.Distance(bind[wrist],bind[arm+1]),1,1));
                }
            }

            void Leg(int i,Vector3 start,Vector3 end)
            {
                var rest=bind[i+1]-bind[i];
                World[i]=Matrix4x4.TRS(start,Quaternion.FromToRotation(rest,end-start),
                    new Vector3(1,(end-start).magnitude/rest.magnitude,1));
            }
        }
    }
}
