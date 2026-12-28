using System.IO;
using System.Collections.Generic;
using UnityEngine;

namespace Hills
{
    internal sealed partial class ResidentRig
    {
        // Tools/Runa/cast.mjs stores the sculpt's rest pose and two influences.
        readonly struct Blend
        {
            public readonly byte Bone,Other;
            public readonly float Weight;
            public Blend(byte materialBone,BinaryReader input)
            {
                Bone=(byte)(materialBone & 127);
                Other=input.ReadByte();
                Weight=input.ReadByte()/255f;
            }
        }

        readonly Blend[] blends;
        const float SculptScale=.18f;

        static readonly float[] HeightFactor={1,.97f,1.025f,.985f,1.04f};
        static readonly Color[] WoolDye={
            Color.white, Tint(0xa0433c), Tint(0x446693), Tint(0xe4b55c), Tint(0x428078)
        };

        static Blend[] ReadSkin(string asset,int variant,Fitted fitted,out Vector3[] points,out Color[] colours,out int[] indices)
        {
            using var input=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>(asset).bytes));
            var weights=new Blend[input.ReadInt32()];
            indices=new int[input.ReadInt32()];
            fitted.ReadBind(input,weights.Length);
            const float scale=.0001f;
            points=new Vector3[weights.Length];
            colours=new Color[weights.Length];
            var knit=new List<int>();
            float brightness=0;
            for(int i=0;i<weights.Length;i++)
            {
                points[i]=new Vector3(input.ReadInt16(),input.ReadInt16(),input.ReadInt16())*scale;
                colours[i]=new Color32(input.ReadByte(),input.ReadByte(),input.ReadByte(),255);
                byte materialBone=input.ReadByte();
                bool redye=variant>0 && (materialBone & 128)!=0;
                if(redye)
                {
                    knit.Add(i);
                    brightness+=colours[i].grayscale;
                }
                weights[i]=new Blend(materialBone,input);
                fitted.UV[i]=new Vector4(input.ReadUInt16()/65535f,input.ReadUInt16()/65535f,fitted.Tile,redye ? -2 : -1);
            }
            // Preserve baked shadows and the lighter or darker jacquard.
            foreach(int i in knit)
            {
                float shade=colours[i].grayscale*knit.Count/brightness;
                var dye=WoolDye[variant]*shade;
                dye.a=1;
                colours[i]=dye;
            }
            for(int i=0;i<indices.Length;i++) indices[i]=input.ReadUInt16();
            return weights;
        }

        static Matrix4x4 Segment(Vector3 start,Vector3 end)
        {
            var axis=end-start;
            return Matrix4x4.TRS(start,Quaternion.FromToRotation(Vector3.down,axis),
                new Vector3(1,axis.magnitude,1));
        }

        Vector3 Shoulder(float side) => new Vector3(side*.5f*shoulders,4.11f,0)*SculptScale;

        readonly Transform[] bones;

        Transform[] BindWalker(SkinnedMeshRenderer skin,Blend[] blends)
        {
            var body=skin.transform;
#if VALLEY_PROOF || WORKER_PROFILE
            fitted.Host=body;
#endif
            var bones=new Transform[fitted.World.Length];
            for(int i=0;i<bones.Length;i++)
            {
                bones[i]=new GameObject("Joint "+i).transform;
                bones[i].SetParent(body,false);
            }
            var weights=new BoneWeight[blends.Length];
            for(int i=0;i<weights.Length;i++)
            {
                var b=blends[i];
                bool swap=b.Weight>.5f;
                weights[i]=new BoneWeight {
                    boneIndex0=swap ? b.Other : b.Bone, weight0=swap ? b.Weight : 1-b.Weight,
                    boneIndex1=swap ? b.Bone : b.Other, weight1=swap ? 1-b.Weight : b.Weight
                };
            }
            Skin.bindposes=fitted.Inverse;
            Skin.boneWeights=weights;
            Skin.RecalculateNormals();
            skin.bones=bones;
            skin.rootBone=body;
            skin.sharedMesh=Skin;
            skin.quality=SkinQuality.Bone2;
            // Cover raised arms, forward reaches and boots through a full stride.
            skin.localBounds=new Bounds(Vector3.up*.55f,Vector3.one*2);
            skin.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            skin.receiveShadows=false;
            return bones;
        }

        void MoveBones(Matrix4x4[] transforms)
        {
            for(int i=0;i<bones.Length;i++)
            {
                var joint=transforms[i];
                bones[i].SetLocalPositionAndRotation((Vector3)joint.GetColumn(3)*stature,
                    Quaternion.LookRotation(joint.GetColumn(2),joint.GetColumn(1)));
                bones[i].localScale=joint.lossyScale*stature;
            }
        }

        void ApplySkin()
        {
            var transforms=fitted.World;
            if(bones!=null)
            {
                MoveBones(transforms);
                return;
            }
            for(int i=0;i<transforms.Length;i++) transforms[i]*=fitted.Inverse[i];
            for(int i=0;i<blends.Length;i++)
            {
                var point=rest[i];
                var blend=blends[i];
                var p=transforms[blend.Bone].MultiplyPoint3x4(point);
                if(blend.Weight>0) p=Vector3.LerpUnclamped(p,transforms[blend.Other].MultiplyPoint3x4(point),blend.Weight);
                posed[i]=p*stature;
            }
            Skin.vertices=posed;
            Skin.RecalculateNormals();
            Skin.RecalculateBounds();
        }
    }
}
