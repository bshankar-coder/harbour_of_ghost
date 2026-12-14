using UnityEngine;

namespace Harbour {
    [RequireComponent(typeof(Camera))]
    public class HarbourLens : MonoBehaviour {
        Material lens;
        void OnEnable() {
            var shader=Shader.Find("Harbour/Lens");
            if(shader && shader.isSupported) lens=new Material(shader){hideFlags=HideFlags.HideAndDontSave};
        }
        void OnRenderImage(RenderTexture source,RenderTexture destination) {
            if(!lens) { Graphics.Blit(source,destination); return; }
            int width=Mathf.Max(1,source.width/4),height=Mathf.Max(1,source.height/4);
            var a=RenderTexture.GetTemporary(width,height,0,RenderTextureFormat.DefaultHDR);
            var b=RenderTexture.GetTemporary(width,height,0,RenderTextureFormat.DefaultHDR);
            a.filterMode=b.filterMode=FilterMode.Bilinear;
            Graphics.Blit(source,a,lens,0);
            lens.SetVector("_Direction",new Vector4(1,0,0,0)); Graphics.Blit(a,b,lens,1);
            lens.SetVector("_Direction",new Vector4(0,1,0,0)); Graphics.Blit(b,a,lens,1);
            lens.SetTexture("_Bloom",a); Graphics.Blit(source,destination,lens,2);
            RenderTexture.ReleaseTemporary(a); RenderTexture.ReleaseTemporary(b);
        }
        void OnDisable() { if(lens) Destroy(lens); }
    }
}
