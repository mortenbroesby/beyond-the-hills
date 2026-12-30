using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine.Networking;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
#endif

namespace Hills
{
    public sealed partial class ValleyGame
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern int ValleyReady();
        [DllImport("__Internal")] static extern int ValleyTakeMusic(int enabled);
        [DllImport("__Internal")] static extern int ValleyFadeMusic(float level);
        [DllImport("__Internal")] static extern void ValleyRememberMusic(int enabled);
        [DllImport("__Internal")] static extern int ValleyNeedsGesture();
        [DllImport("__Internal")] static extern float ValleyCanvasWidth();
        bool awaitingOpening=true, browserTheme, needsMusicGesture;

        bool WaitForOpening()
        {
            if(!awaitingOpening) return false;
            // LateUpdate can paint beneath the splash. Start the daylight hold
            // after the loader's 450 ms fade, even on a slow first download.
            daylight=-.45f;
            if(ValleyReady()==0) return true;
            awaitingOpening=false;
            // -1 is muted, 0 uses Unity, 1 keeps the already audible browser voice.
            int title=ValleyTakeMusic(music ? 1 : 0);
            if(music!=(title>=0)) TogglePreference(MusicKey,ref music);
            browserTheme=title==1;
            needsMusicGesture=title==0 && ValleyNeedsGesture()!=0;
            if(browserTheme) gain=1;
            return true;
        }

        bool requestedResidentMaps;

        // The three views create separate materials. Global shader samplers
        // update all of them, including worlds created while loading.
        static void SetResidentMaps(Texture2D colour,Texture2D relief)
        {
            Shader.SetGlobalTexture("_RunaColour",colour);
            Shader.SetGlobalTexture("_RunaRelief",relief);
        }

        static Texture2D DecodeMap(TextAsset png)
        {
            var map=new Texture2D(2,2,TextureFormat.RGBA32,true,true);
            if(map.LoadImage(png.bytes,true)) return map;
            Destroy(map);
            return null;
        }

        IEnumerator LoadResidentMaps()
        {
            var colour=Addressables.LoadAssetAsync<TextAsset>("RunaColour");
            var relief=Addressables.LoadAssetAsync<TextAsset>("RunaRelief");
            try
            {
                yield return colour;
                yield return relief;
                if(colour.Status!=AsyncOperationStatus.Succeeded || relief.Status!=AsyncOperationStatus.Succeeded)
                    yield break;
                var dye=DecodeMap(colour.Result);
                var bump=DecodeMap(relief.Result);
                if(!dye || !bump)
                {
                    Destroy(dye);
                    Destroy(bump);
                    yield break;
                }
                SetResidentMaps(dye,bump);
                Debug.Log("Resident detail ready");
            }
            finally
            {
                Addressables.Release(colour);
                Addressables.Release(relief);
            }
        }

        [DllImport("__Internal")] static extern string ValleyArtUrl(string key);
        readonly Dictionary<string,Texture2D> details=new();

        // Switching worlds while a texture arrives reuses the pending request.
        // Ground callbacks always target the current world.
        readonly HashSet<string> pendingArt=new();

        Texture2D SceneryDetail(string key)
        {
            if(details.TryGetValue(key,out var image)) return image;
            if(!pendingArt.Contains(key))
                StartCoroutine(DownloadArt(key,t=> { if(world) world.FinishScenery(key,t); }));
            // An absent manifest entry cannot deliver a later update.
            return pendingArt.Contains(key) ? null : Resources.Load<Texture2D>(key);
        }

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
            if(world) world.FinishScenery(key,null);
            Debug.LogWarning("Keeping the local preview for "+key);
        }
#endif

        void DetailLandscape()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if(!requestedResidentMaps)
            {
                requestedResidentMaps=true;
                SetResidentMaps(Resources.Load<Texture2D>("RunaColour"),Resources.Load<Texture2D>("RunaRelief"));
                StartCoroutine(LoadResidentMaps());
            }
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
