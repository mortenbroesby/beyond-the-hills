using System;
using System.Buffers;
using System.IO;
using System.IO.Compression;
using System.Text;
using UnityEngine;

namespace Hills
{
    // The marker commits a slot. Sequence breaks ties only if the marker is lost.
    internal static class CheckpointStore
    {
        // Leave space for settings and metadata within Web PlayerPrefs.
        const int MaxCharacters = 450 * 1024;
        const int MaxBytes = 8 * 1024 * 1024;
        static string Prefix => ValleySave.Prefix+(ValleySave.StressSlot ? "crowd." : "");
        static string Marker => Prefix + "head";

        internal static string Encode(ValleySave save)
        {
            string json = JsonUtility.ToJson(save);
            int size = Encoding.UTF8.GetByteCount(json);
            if (size > MaxBytes) return null;
            using var buffer = new MemoryStream();
            byte[] data = ArrayPool<byte>.Shared.Rent(size);
            try
            {
                int count = Encoding.UTF8.GetBytes(json, 0, json.Length, data, 0);
                using var gzip = new GZipStream(buffer, System.IO.Compression.CompressionLevel.Fastest, true);
                gzip.Write(data, 0, count);
            }
            finally { ArrayPool<byte>.Shared.Return(data, clearArray: true); }
            if (buffer.Length > MaxCharacters / 4 * 3) return null;
            return Convert.ToBase64String(buffer.GetBuffer(), 0, (int)buffer.Length);
        }

        static ValleySave Read(int slot) => Decode(PlayerPrefs.GetString(Prefix + slot, ""));

        static ValleySave Decode(string encoded)
        {
            if (encoded.Length == 0 || encoded.Length > MaxCharacters) return null;
            try
            {
                byte[] data = Convert.FromBase64String(encoded);
                if (data.Length < 18) return null;
                // GZip ends with the uncompressed length in little-endian order.
                int i = data.Length - 4;
                int size = data[i] | data[i+1]<<8 | data[i+2]<<16 | data[i+3]<<24;
                if (size <= 0 || size > MaxBytes) return null;
                using var gzip = new GZipStream(new MemoryStream(data), CompressionMode.Decompress);
                byte[] bytes = ArrayPool<byte>.Shared.Rent(size);
                try
                {
                    int offset = 0;
                    while (offset < size)
                    {
                        int count = gzip.Read(bytes, offset, size - offset);
                        if (count == 0) return null;
                        offset += count;
                    }
                    if (gzip.ReadByte() != -1) return null;
                    return ValleySave.Parse(Encoding.UTF8.GetString(bytes, 0, size));
                }
                finally { ArrayPool<byte>.Shared.Return(bytes, clearArray: true); }
            }
            catch (FormatException) { return null; }
            catch (InvalidDataException) { return null; }
            catch (IOException) { return null; }
        }

        internal static ValleySave Latest(out int slot)
        {
            int head = PlayerPrefs.GetInt(Marker, -1);
            if (head == 0 || head == 1)
            {
                slot = head;
                var current = Read(head);
                if (current != null) return current;
                slot = 1 - head;
                return Read(slot);
            }
            var first = Read(0);
            var second = Read(1);
            slot = (second?.Sequence ?? 0) > (first?.Sequence ?? 0) ? 1 : 0;
            return slot == 0 ? first : second;
        }

        // Keep only the last immutable payload. A loaded Town may already be in play.
        static (string prefix, int slot, string payload, long sequence) published;

        static long ActiveSequence(out int active)
        {
            active = PlayerPrefs.GetInt(Marker, -1);
            if (published.prefix == Prefix && published.slot == active &&
                PlayerPrefs.GetString(Prefix + active) == published.payload)
                return published.sequence;

            return Latest(out active)?.Sequence ?? 0;
        }

        internal static ValleySave Publish(ValleySave save)
        {
            long current = ActiveSequence(out int active);
            save.Sequence = current + 1;
            string encoded = Encode(save);
            var copy = encoded == null ? null : Decode(encoded);
            if (copy == null) return null;
            string target = Prefix + (1 - active);
            string previous = PlayerPrefs.GetString(target, "");
            try
            {
                // A fallback may be the only readable slot. Commit its marker
                // before staging a new value at the old, damaged head.
                if (current != 0 && PlayerPrefs.GetInt(Marker, -1) != active)
                {
                    PlayerPrefs.SetInt(Marker, active);
                    PlayerPrefs.Save();
                }
                PlayerPrefs.SetString(target, encoded);
                if (PlayerPrefs.GetString(target) != encoded)
                {
                    Restore(target, previous, active);
                    return null;
                }
                PlayerPrefs.SetInt(Marker, 1 - active);
                PlayerPrefs.Save();
                published = (Prefix, 1 - active, encoded, copy.Sequence);
                return copy;
            }
            catch (PlayerPrefsException)
            {
                Restore(target, previous, active);
                return null;
            }
        }

        static void Restore(string target, string previous, int active)
        {
            try
            {
                PlayerPrefs.SetInt(Marker, active);
                if (previous.Length == 0) PlayerPrefs.DeleteKey(target);
                else PlayerPrefs.SetString(target, previous);
                PlayerPrefs.Save();
            }
            catch (PlayerPrefsException) { /* The active payload was never overwritten. */ }
        }
    }
}
