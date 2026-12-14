using UnityEngine;

namespace Harbour {
    public class HarbourWeather : MonoBehaviour {
        const int Count=280;
        Mesh mesh;
        MeshRenderer rain;
        Vector3[] drops=new Vector3[Count],vertices=new Vector3[Count*4];
        HarbourGame game;
        System.Random random=new System.Random(815);
        float Range(float a,float b) {return a+(float)random.NextDouble()*(b-a);}
        void Start() {
            game=FindAnyObjectByType<HarbourGame>();
            mesh=new Mesh{name="Local rain streaks"}; mesh.MarkDynamic();
            var uv=new Vector2[Count*4]; var triangles=new int[Count*6];
            for(int i=0;i<Count;i++) {
                drops[i]=new Vector3(Range(-12,12),Range(.2f,12),Range(-12,12));
                int v=i*4,t=i*6;
                uv[v]=new Vector2(0,0); uv[v+1]=new Vector2(1,0); uv[v+2]=new Vector2(1,1); uv[v+3]=new Vector2(0,1);
                triangles[t]=v;triangles[t+1]=v+1;triangles[t+2]=v+2;triangles[t+3]=v;triangles[t+4]=v+2;triangles[t+5]=v+3;
            }
            mesh.vertices=vertices; mesh.uv=uv; mesh.triangles=triangles;
            gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            rain=gameObject.AddComponent<MeshRenderer>(); rain.sharedMaterial=new Material(Shader.Find("Harbour/Rain"));
            rain.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            rain.receiveShadows=false;
        }
        void LateUpdate() {
            if(!game || !game.player || !rain) return;
            Vector3 centre=game.player.transform.position;
            rain.enabled=!(Mathf.Abs(centre.x)<8.6f && centre.z>9.8f && centre.z<34);
            if(!rain.enabled) return;
            transform.position=new Vector3(centre.x,0,centre.z);
            Vector3 across=game.player.view.transform.right*.006f;
            for(int i=0;i<Count;i++) {
                drops[i]+=new Vector3(-1,-16,.3f)*Time.deltaTime;
                if(drops[i].y<.1f) drops[i]=new Vector3(Range(-12,12),Range(11,12),Range(-12,12));
                Vector3 p=drops[i],top=p+new Vector3(.025f,.45f,-.008f); int v=i*4;
                vertices[v]=p-across; vertices[v+1]=p+across; vertices[v+2]=top+across; vertices[v+3]=top-across;
            }
            mesh.vertices=vertices; mesh.RecalculateBounds();
        }
        void OnDestroy() {if(mesh) Destroy(mesh); if(rain && rain.sharedMaterial) Destroy(rain.sharedMaterial);}
    }
}
