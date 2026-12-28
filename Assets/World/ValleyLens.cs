using UnityEngine;

namespace Hills
{
    // Only on the world camera. The title, UI Toolkit and room cameras bypass this pass.
    public sealed class ValleyLens : MonoBehaviour
    {
        public Material Filter;
        void OnRenderImage(RenderTexture source,RenderTexture destination)
        {
            if(Filter && Filter.shader.isSupported) Graphics.Blit(source,destination,Filter);
            else Graphics.Blit(source,destination);
        }
    }
}
