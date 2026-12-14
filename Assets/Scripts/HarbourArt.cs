using UnityEngine;
using UnityEngine.Rendering;

namespace Harbour {
    public static class HarbourArt {
        public static Material Surface(string name) { return Resources.Load<Material>("HarbourArt/"+name); }

        public static GameObject Prop(string name, Transform parent, Vector3 position, Vector3 dimensions, float yaw=0) {
            var prefab=Resources.Load<GameObject>("HarbourArt/"+name);
            if(!prefab) throw new System.InvalidOperationException("Environment art missing: "+name+". Run Harbour/Rebuild environment art.");
            var instance=Object.Instantiate(prefab,parent);
            instance.transform.position=position;
            instance.transform.rotation=Quaternion.Euler(0,yaw,0);
            instance.transform.localScale=dimensions;
            return instance;
        }

        public static void Dress(Transform root, Material metal, Material dark, Material amber) {
            QualitySettings.pixelLightCount=8;
            QualitySettings.shadows=ShadowQuality.All;
            QualitySettings.shadowDistance=65;
            QualitySettings.shadowResolution=ShadowResolution.High;
            QualitySettings.antiAliasing=4;
            QualitySettings.realtimeReflectionProbes=true;
            RenderSettings.ambientMode=AmbientMode.Trilight;
            RenderSettings.ambientSkyColor=new Color(.24f,.32f,.43f);
            RenderSettings.ambientEquatorColor=new Color(.12f,.19f,.23f);
            RenderSettings.ambientGroundColor=new Color(.065f,.08f,.095f);
            var sky=new Material(Shader.Find("Skybox/Procedural"));
            sky.SetColor("_SkyTint",new Color(.12f,.2f,.32f));
            sky.SetColor("_GroundColor",new Color(.025f,.04f,.06f));
            sky.SetFloat("_Exposure",.25f); sky.SetFloat("_AtmosphereThickness",.6f);
            sky.SetFloat("_SunSize",.015f); RenderSettings.skybox=sky;
            Camera.main.clearFlags=CameraClearFlags.Skybox;
            Camera.main.depthTextureMode=DepthTextureMode.Depth;

            Prop("Barrier",root,new Vector3(-4,0,-24),new Vector3(2.4f,.85f,.55f),-8);
            Prop("Barrier",root,new Vector3(4,0,-24),new Vector3(2.4f,.85f,.55f),6);
            Prop("Barrier",root,new Vector3(19,0,27),new Vector3(2.4f,.85f,.55f),90);
            Prop("Drum",root,new Vector3(18.5f,0,10),new Vector3(.65f,.95f,.65f),42);
            Prop("Crate",root,new Vector3(18.3f,0,8.5f),new Vector3(1.1f,.8f,.85f),-12);

            // Architectural scale and silhouettes remain outside investigation routes.
            foreach(float x in new[]{-8.3f,8.3f}) {
                for(int z=11;z<=32;z+=4) Cube(root,"Warehouse steel upright",new Vector3(x,2.8f,z),new Vector3(.16f,5.6f,.18f),dark);
                Cube(root,"Rain gutter",new Vector3(x,5.65f,22),new Vector3(.22f,.15f,24),metal);
            }
            Cube(root,"Warehouse roof",new Vector3(0,5.85f,22),new Vector3(16.8f,.16f,24),metal);
            foreach(float x in new[]{-6.2f,6.2f}) {
                Cube(root,"Gate hazard bollard",new Vector3(x,.45f,8.8f),new Vector3(.2f,.9f,.2f),amber);
            }
            // Distant dock cranes give the seaward horizon a port silhouette.
            foreach(float z in new[]{9f,40f,66f}) {
                Vector3 p=new Vector3(40,0,z);
                Cube(root,"Distant crane mast",p+Vector3.up*10,new Vector3(.7f,20,.7f),dark);
                Cube(root,"Distant crane jib",p+new Vector3(-5,19,0),new Vector3(19,.6f,.7f),dark);
                Cube(root,"Crane hoist cable",p+new Vector3(-12,13,0),new Vector3(.04f,12,.04f),dark);
                Cube(root,"Crane counterweight",p+new Vector3(3,18,0),new Vector3(3,2,2),metal);
            }
            foreach(float z in new[]{-19f,-7f,5f,23f}) {
                Cube(root,"Quay mooring base",new Vector3(20.4f,.08f,z),new Vector3(.8f,.16f,.7f),dark);
                var bollard=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                bollard.name="Cast iron mooring bollard"; bollard.transform.SetParent(root);
                bollard.transform.position=new Vector3(20.4f,.38f,z);
                bollard.transform.localScale=new Vector3(.32f,.3f,.32f);
                bollard.GetComponent<Renderer>().sharedMaterial=dark;
                Cube(root,"Mooring cap",new Vector3(20.4f,.67f,z),new Vector3(.62f,.12f,.32f),dark);
            }
            var probeObject=new GameObject("Local wet-surface reflections"); probeObject.transform.SetParent(root);
            probeObject.transform.position=new Vector3(0,3,-1);
            var probe=probeObject.AddComponent<ReflectionProbe>();
            probe.mode=ReflectionProbeMode.Realtime; probe.refreshMode=ReflectionProbeRefreshMode.ViaScripting;
            probe.timeSlicingMode=ReflectionProbeTimeSlicingMode.AllFacesAtOnce;
            probe.resolution=128; probe.size=new Vector3(48,16,70); probe.boxProjection=true;
            probe.clearFlags=ReflectionProbeClearFlags.Skybox; probe.cullingMask=~(1<<2); probe.intensity=.7f;
            probeObject.AddComponent<HarbourReflection>();
        }

        static void Cube(Transform parent,string name,Vector3 p,Vector3 scale,Material material) {
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube); go.name=name;
            go.transform.SetParent(parent); go.transform.position=p; go.transform.localScale=scale;
            go.GetComponent<Renderer>().sharedMaterial=material;
        }
    }

    public class HarbourReflection : MonoBehaviour {
        void Start() { GetComponent<ReflectionProbe>().RenderProbe(); }
    }
}
