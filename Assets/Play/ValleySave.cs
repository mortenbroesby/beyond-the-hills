using System;
using UnityEngine;

namespace Hills
{
    // Alternating local checkpoints. Only advance the head after a readable write.
    [Serializable]
    public sealed class ValleySave
    {
        public string Build;
        static string CurrentBuild => Application.version + "/" + Application.buildGUID;
        public Town Town;
        public bool Overview, ChoosingMayor;
        public float X, Z, Size, Seconds;
        public string When;
#if UNITY_EDITOR
        internal static readonly string EditorScope = "editor." + Hash128.Compute(Application.dataPath) + ".";
#else
        internal const string EditorScope = "";
#endif
        public static string Prefix = EditorScope + "hills1.";
        public long Sequence;
        internal static bool StressSlot;

        public static ValleySave Load() => CheckpointStore.Latest(out _);

        internal static ValleySave Parse(string json,bool temporary=false)
        {
            try
            {
                var save=JsonUtility.FromJson<ValleySave>(json);
                var t=save?.Town;
                if(save==null || save.Sequence<=0 || save.Sequence==long.MaxValue ||
                    save.Build!=CurrentBuild || t==null || t.StressTest!=StressSlot) return null;
                if((t.District || t.Hillside) && !temporary) return null;
                if(save.ChoosingMayor && (t.SoloJourney || t.Steward>=0 || t.Cave.Active || t.Depth>0)) return null;
                return SettlementCheckpoint.Accepts(t,save.Overview) ? save : null;
            }
            catch(Exception) { return null; }
        }

        // Temporary playtests never touch either persistent slot.
        public ValleySave Write(bool temporary=false)
        {
            Build=CurrentBuild;
            When=DateTime.Now.ToString("dd MMM  HH:mm");
            if(temporary)
            {
                Sequence=1;
                return Parse(JsonUtility.ToJson(this),true);
            }
            return CheckpointStore.Publish(this);
        }
    }
}
