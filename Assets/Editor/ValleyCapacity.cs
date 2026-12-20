using System;
using System.Text;
using Hills;
using UnityEngine;
using Stopwatch = System.Diagnostics.Stopwatch;

// Opt-in Editor proof. Never use the player's checkpoint keys.
public static class ValleyCapacity
{
    public static void Run()
    {
        foreach (Valley map in Enum.GetValues(typeof(Valley)))
        {
            string original = ValleySave.Prefix;
            string prefix = "capacity." + Guid.NewGuid().ToString("N") + ".";
            ValleySave.Prefix = prefix;
            try
            {
                var town = Town.NewValley(0, map, Difficulty.Easy);
                MeasureRoute(town, 3, 1, 100);
                MeasureRoute(town, -116, 83, 5);
                CheckPair(town, false);
                Require(town.MoveTo(-116, 83) == "", "Cannot start walk");
                for (int i = 0; i < 12000 && town.HasTarget; i++) town.Tick(.05f);
                Require(!town.HasTarget && town.BuildRoad(-116, 83, -115, 83), "Cannot pave after walk");
                CheckPair(town, true);
                if (map == Valley.Meadow) CheckGrowth(prefix);
            }
            finally
            {
                ValleySave.Prefix = original;
                PlayerPrefs.DeleteKey(prefix + "0");
                PlayerPrefs.DeleteKey(prefix + "1");
                PlayerPrefs.DeleteKey(prefix + "head");
                PlayerPrefs.Save();
            }
        }
        Debug.Log("CAPACITY PASS");
    }

    static void CheckGrowth(string prefix)
    {
        var save = CheckpointTrial.Developed();
        Require(save.Write()!=null && save.Write()!=null, "Developed write failed");
        Debug.Log($"CAPACITY developed sites={save.Town.Sites.Count} pairBytes={CheckpointTrial.Bytes(PlayerPrefs.GetString(prefix+"0"))+CheckpointTrial.Bytes(PlayerPrefs.GetString(prefix+"1"))}");
        CheckpointTrial.Expand(save.Town);
        string raw=JsonUtility.ToJson(save);
        Debug.Log($"CAPACITY stress sites={save.Town.Sites.Count} rawPairBytes={2*CheckpointTrial.Bytes(raw)}");
        Require(save.Write()!=null && save.Write()!=null, "Stress write failed");
        Debug.Log($"CAPACITY stress packedPairBytes={CheckpointTrial.Bytes(PlayerPrefs.GetString(prefix+"0"))+CheckpointTrial.Bytes(PlayerPrefs.GetString(prefix+"1"))}");
        CheckpointTrial.Damage(prefix, save);
    }

    static void CheckPair(Town town, bool travelled)
    {
        string prefix = ValleySave.Prefix;
        var save = new ValleySave { Town = town, Size = 10, Seconds = travelled ? 120 : 0 };
        Require(save.Write()!=null, "First write failed");
        string first = prefix + PlayerPrefs.GetInt(prefix + "head");
        string json = PlayerPrefs.GetString(first);
        if (!travelled)
        {
            CheckpointTrial.Foreign(first, save);
            Require(ValleySave.Load() == null, "Accepted foreign checkpoint");
            PlayerPrefs.SetString(first, json);
        }

        save.Seconds++;
        Require(save.Write()!=null, "Second write failed");
        string second = prefix + PlayerPrefs.GetInt(prefix + "head");
        Require(first != second, "Checkpoint did not rotate");
        var latest = ValleySave.Load();
        Require(latest != null && latest.Seconds == save.Seconds, "Latest checkpoint lost");
        int bytes = Encoding.UTF8.GetByteCount(json) + Encoding.UTF8.GetByteCount(PlayerPrefs.GetString(second));
        PlayerPrefs.SetString(second, "{}");
        var backup = ValleySave.Load();
        Require(backup != null && backup.Seconds == save.Seconds - 1, "Backup lost");
        foreach (var restored in new[] { latest.Town, backup.Town })
            Require(restored.Map == town.Map && restored.Known(-116, 83) == travelled &&
                restored.Road(-116, 83) == travelled, "Restored geography differs");
        Debug.Log($"CAPACITY {town.Map} travelled={travelled} pairBytes={bytes}");
    }

    static void MeasureRoute(Town town, int x, int z, int count)
    {
        float cost = town.TravelTime(0, 1, x, z);
        Require(cost > 0, "Unreachable route");
        // Some Unity runtimes return zero even when a managed array is allocated.
        long before = GC.GetAllocatedBytesForCurrentThread();
        var probe = new byte[4096];
        bool supported = GC.GetAllocatedBytesForCurrentThread() - before >= probe.Length;
        GC.KeepAlive(probe);
        var timer = new Stopwatch();
        long start = GC.GetAllocatedBytesForCurrentThread();
        timer.Start();
        for (int i = 0; i < count; i++)
            Require(town.TravelTime(0, 1, x, z) == cost, "Route cost changed");
        timer.Stop();
        long bytes = GC.GetAllocatedBytesForCurrentThread() - start;
        string allocation = supported ? bytes.ToString() : "unavailable";
        Debug.Log($"CAPACITY {town.Map} to=({x},{z}) cost={cost} count={count} totalMs={timer.Elapsed.TotalMilliseconds:F3} totalBytes={allocation}");
    }

    static void Require(bool ok, string issue)
    {
        if (!ok) throw new InvalidOperationException(issue);
    }
}
