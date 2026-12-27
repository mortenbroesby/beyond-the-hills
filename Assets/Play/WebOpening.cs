using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine.Networking;
#endif

namespace Hills
{
    public sealed partial class ValleyGame
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern int ValleyOpening();
        bool awaitingOpening=true;

        bool WaitForOpening()
        {
            if(!awaitingOpening) return false;
            int request=ValleyOpening();
            if(request<0) return true;
            awaitingOpening=false;
            if(playing || panel!=Panel.Title) return false;
            if(request==1) Settings();
            else if(request>=2 && request<=5)
            {
                pendingOpening=(request<=3,request%2==0 ? Difficulty.Easy : Difficulty.Normal);
                if(saved!=null) ConfirmFrom(Panel.StartOver);
                else StartChosenValley();
            }
            return true;
        }

        [DllImport("__Internal")] static extern string ValleyArtUrl(string key);
        readonly Dictionary<string,Texture2D> details=new();

        // Switching worlds while a texture arrives reuses the pending request.
        // Ground callbacks always target the current world.
        readonly HashSet<string> pendingArt=new();

        IEnumerator DownloadArt(string key,System.Action<Texture2D> apply)
        {
            string url=ValleyArtUrl(key);
            if(string.IsNullOrEmpty(url) || !pendingArt.Add(key)) yield break;
            for(int attempt=0;attempt<2;attempt++)
            {
                using var request=UnityWebRequestTexture.GetTexture(url,true);
                request.timeout=30;
                yield return request.SendWebRequest();
                if(request.result!=UnityWebRequest.Result.Success) continue;
                var sheet=DownloadHandlerTexture.GetContent(request);
                if(!sheet) continue;
                sheet.wrapMode=key is "Grass" or "Clover" ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
                sheet.filterMode=FilterMode.Bilinear;
                pendingArt.Remove(key);
                details[key]=sheet;
                apply(sheet);
                yield break;
            }
            pendingArt.Remove(key);
            Debug.LogWarning("Keeping the local preview for "+key);
        }
#endif

        void DetailLandscape()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            foreach(string key in new[]{"Grass","Clover"})
            {
                if(details.TryGetValue(key,out var full)) world.SetGroundArt(key,full);
                else StartCoroutine(DownloadArt(key,t=> { if(world) world.SetGroundArt(key,t); }));
            }
#endif
        }

        Texture2D Illustration(string key,System.Action<Texture2D> apply)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if(details.TryGetValue(key,out var full)) return full;
            StartCoroutine(DownloadArt(key,apply));
#endif
            return Resources.Load<Texture2D>(key);
        }
    }
}
