#if UNITY_EDITOR || VALLEY_PROFILE
using System;
using System.Text;
using UnityEngine;

namespace Hills
{
    // Same deterministic settlement for the Editor and packaged restart checks.
    public static class CheckpointTrial
    {
        public static void Require(bool ok, string issue)
        {
            if (!ok) throw new InvalidOperationException(issue);
        }

        public static ValleySave Developed()
        {
            var town = Town.NewValley(7, Valley.Meadow, Difficulty.Easy);
            Require(town.MoveTo(-116,83) == "", "Cannot start checkpoint walk");
            for (int i=0; i<12000 && town.HasTarget; i++) town.Tick(.05f);
            Require(!town.HasTarget && town.BuildRoad(-116,83,-115,83), "Cannot pave distant road");
            town.Tick(300);
            Require(town.Sites.Count >= 8 && town.Workers[0].Add(Good.Grain, 20), "Cannot stock settlement");
            return new ValleySave { Town=town, X=-116, Z=83, Size=8, Seconds=400 };
        }

        public static void Expand(Town town)
        {
            // Synthetic long-term pressure. Use legal yards without waiting for construction.
            Array.Fill(town.Discovered, -1);
            for (int z=-330; z<=330 && town.Sites.Count<750; z+=2)
            for (int x=-330; x<=330 && town.Sites.Count<750; x+=2)
                town.Place(Kind.Cottage,x,z);
            Require(town.Sites.Count==750,"Legal yards "+town.Sites.Count);
        }

        public static void Foreign(string key, ValleySave save)
        {
            save.Build = "foreign";
            PlayerPrefs.SetString(key, CheckpointStore.Encode(save));
        }

        public static void Damage(string prefix, ValleySave save)
        {
            string marker=prefix+"head";
            int active=PlayerPrefs.GetInt(marker);
            string key=prefix+active, other=prefix+(1-active);
            string latest=PlayerPrefs.GetString(key), backup=PlayerPrefs.GetString(other);
            long sequence=save.Sequence;
            PlayerPrefs.SetInt(marker,17);
            Require(ValleySave.Load()?.Sequence==sequence, "Damaged marker hid latest save");
            PlayerPrefs.DeleteKey(marker);
            Require(ValleySave.Load()?.Sequence==sequence, "Missing marker hid latest save");
            PlayerPrefs.SetInt(marker,active);
            save.Sequence++;
            PlayerPrefs.SetString(other, CheckpointStore.Encode(save));
            PlayerPrefs.Save();
            Require(ValleySave.Load()?.Sequence==sequence, "Unpublished slot won");
            PlayerPrefs.SetString(other,backup);
            var worker=save.Town.Workers[0];
            string name=worker.Name;
            byte[] noise=new byte[500000];
            new System.Random(17).NextBytes(noise);
            worker.Name=Convert.ToBase64String(noise);
            Require(save.Write()==null && PlayerPrefs.GetString(key)==latest &&
                PlayerPrefs.GetString(other)==backup, "Oversized write displaced a checkpoint");
            worker.Name=name;
            var map=save.Town.Map;
            save.Town.Map=(Valley)ValleyDefinition.Count;
            Require(save.Write()==null && PlayerPrefs.GetString(other)==backup, "Invalid candidate displaced backup");
            PlayerPrefs.SetString(key, latest.Substring(0,latest.Length-4));
            Require(ValleySave.Load()?.Sequence==sequence-1, "Truncated data hid backup");
            Require(save.Write()==null && ValleySave.Load()?.Sequence==sequence-1, "Lost sole good slot");
            save.Town.Map=map;
            Require(save.Write()!=null && ValleySave.Load()?.Sequence==sequence, "Failed to repair slot");
        }

#if VALLEY_PROFILE
        public static string Phase
        {
            get
            {
#if UNITY_WEBGL
                return new Uri(Application.absoluteURL).Query switch
                {
                    "?checkpoint=calendar" => "calendar",
                    "?checkpoint=week" => "week",
                    "?checkpoint=crowd" => "crowd",
                    "?checkpoint=winter" => "winter",
                    "?checkpoint=cost" => "cost",
                    "?checkpoint=write" => "write",
                    "?checkpoint=latest" => "latest",
                    "?checkpoint=backup" => "backup",
                    "?checkpoint=stress" => "stress",
                    _ => null
                };
#else
                var args=Environment.GetCommandLineArgs();
                int index=Array.IndexOf(args,"-checkpoint");
                return index>=0 && index+1<args.Length ? args[index+1] : null;
#endif
            }
        }

        internal static void Clear()
        {
            foreach (string suffix in new[]{"0","1","head"})
                PlayerPrefs.DeleteKey(ValleySave.Prefix+suffix);
            PlayerPrefs.Save();
        }

        static void Pair(ValleySave save)
        {
            Require(save.Write()!=null, "First checkpoint failed");
            save.Seconds++;
            Require(save.Town.Workers[0].Add(Good.Grain), "Missing inventory space");
            Require(save.Write()!=null, "Second checkpoint failed");
            string prefix=ValleySave.Prefix;
            int pair=Bytes(PlayerPrefs.GetString(prefix+"0"))+Bytes(PlayerPrefs.GetString(prefix+"1"));
            Debug.Log($"CHECKPOINT sites={save.Town.Sites.Count} pairBytes={pair}");
        }

        internal static void CheckReplacement(ValleySave source)
        {
            Clear();
            var first=source.Write();
            source.Seconds++;
            var second=source.Write();
            Require(first!=null && second!=null && second.Sequence==2, "Rotation failed");
            second.Town.Coins++;
            Require(second.Town.Coins!=source.Town.Coins &&
                ValleySave.Load().Town.Coins==source.Town.Coins, "Shared checkpoint state");
            string prefix=ValleySave.Prefix;
            int head=PlayerPrefs.GetInt(prefix+"head");
            string backup=PlayerPrefs.GetString(prefix+(1-head));
            PlayerPrefs.SetString(prefix+head,"damaged");
            Require(source.Write()?.Sequence==2 && PlayerPrefs.GetString(prefix+(1-head))==backup,
                "Replaced sole readable slot");
            PlayerPrefs.SetInt(prefix+"head",1-head);
            Require(source.Write()?.Sequence==2 && PlayerPrefs.GetString(prefix+(1-head))==backup,
                "Ignored changed marker");
            Clear();
        }

        public static void Run(string phase)
        {
            string prefix=ValleySave.Prefix;
            if (phase=="write")
            {
                Clear();
                Pair(Developed());
            }
            else
            {
                var save=ValleySave.Load();
                bool backup=phase=="backup";
                Require(save!=null && save.Sequence==(backup ? 1 : 2) && save.Seconds==(backup ? 400 : 401) &&
                    save.Town.Workers[0].Count(Good.Grain)==(backup ? 20 : 21) &&
                    save.Town.Road(-116,83) && save.Town.Known(-116,83) &&
                    save.Town.Sites.Count==(phase=="stress" ? 750 : Developed().Town.Sites.Count), "Cold recovery failed: "+phase);
                if (phase=="latest")
                {
                    Damage(prefix,save);
                    string active=prefix+PlayerPrefs.GetInt(prefix+"head");
                    PlayerPrefs.SetString(active,"truncated");
                    PlayerPrefs.Save();
                }
                else if (backup)
                {
                    Clear();
                    Expand(save.Town);
                    Pair(save);
                }
                else
                {
                    Require(phase=="stress", "Unknown checkpoint phase");
                    Foreign(prefix+"0",save);
                    Foreign(prefix+"1",save);
                    Require(ValleySave.Load()==null, "Accepted a foreign build");
                    Clear();
                    // A shorter payload must not inherit the end of the stress save.
                    var small=Developed();
                    var copy=small.Write();
                    int sites=small.Town.Sites.Count;
                    Require(copy!=null && copy.Town.Sites.Count==sites &&
                        ValleySave.Load()?.Town.Sites.Count==sites,"Small save after stress");
                    string key=prefix+PlayerPrefs.GetInt(prefix+"head");
                    byte[] data=Convert.FromBase64String(PlayerPrefs.GetString(key));
                    int size=Bytes(JsonUtility.ToJson(small));
                    Require(BitConverter.ToInt32(data,data.Length-4)==size,"Unexpected gzip payload length");
                    Clear();
                }
            }
            Debug.Log("CHECKPOINT PASS "+phase);
        }
#endif

        public static int Bytes(string text) => Encoding.UTF8.GetByteCount(text);
    }
}
#endif
