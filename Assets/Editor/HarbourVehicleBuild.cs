using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Original mesh source for the unmarked sedan; generated assets are editable Unity meshes.
public static class HarbourVehicleBuild {
    const string Folder="Assets/Resources/HarbourArt/Vehicle/";
    static GameObject root;
    static Material paint,glass,rubber,chrome,red,white,dark;
    [MenuItem("Harbour/Rebuild sedan model")]
    public static void Build() {
        Directory.CreateDirectory(Folder); AssetDatabase.Refresh();
        paint=Mat("Graphite paint",new Color(.065f,.085f,.10f),.7f,.82f);
        glass=Mat("Smoked automotive glass",new Color(.055f,.13f,.16f),.25f,.96f);
        rubber=Mat("Tyre rubber",new Color(.022f,.025f,.028f),0,.12f);
        chrome=Mat("Brushed alloy",new Color(.38f,.43f,.46f),.85f,.7f);
        dark=Mat("Trim",new Color(.025f,.035f,.04f),.1f,.45f);
        red=Mat("Rear lenses",new Color(.45f,.012f,.006f),.2f,.6f);
        white=Mat("Headlight lenses",new Color(.68f,.78f,.77f),.3f,.85f);
        red.EnableKeyword("_EMISSION"); red.SetColor("_EmissionColor",new Color(.35f,.008f,.002f));
        root=new GameObject("Unmarked sedan");
        var sections=new List<Vector3[]>();
        float[] zs={-2.25f,-2.1f,-1.7f,-1.3f,-.85f,0,.85f,1.3f,1.7f,2.1f,2.25f};
        foreach(float z in zs) {
            float taper=Mathf.Lerp(1,.84f,Mathf.InverseLerp(1.7f,2.25f,Mathf.Abs(z)));
            float top=.98f-Mathf.Max(0,Mathf.Abs(z)-1.6f)*.18f;
            float w=.94f*taper;
            sections.Add(new[]{new Vector3(-w*.86f,.35f,z),new Vector3(w*.86f,.35f,z),
                new Vector3(w,.55f,z),new Vector3(w,top-.12f,z),new Vector3(w*.90f,top,z),
                new Vector3(-w*.90f,top,z),new Vector3(-w,top-.12f,z),new Vector3(-w,.55f,z)});
        }
        Loft("Sculpted body shell",sections,paint);
        // Four sloping cabin sections supply roof, windscreen and rear window.
        var cabin=new List<Vector3[]>();
        float[] cz={-1.30f,-.78f,.45f,1.15f};
        float[] cy={1.0f,1.52f,1.50f,1.0f};
        for(int i=0;i<4;i++) {
            float w=i==0 || i==3?.85f:.72f;
            cabin.Add(new[]{new Vector3(-.85f,.97f,cz[i]),new Vector3(.85f,.97f,cz[i]),
                new Vector3(w,cy[i],cz[i]),new Vector3(-w,cy[i],cz[i])});
        }
        Loft("Cabin and roof",cabin,paint);
        Quad("Windscreen",new Vector3(-.70f,1.49f,.47f),new Vector3(.70f,1.49f,.47f),new Vector3(.81f,1.02f,1.13f),new Vector3(-.81f,1.02f,1.13f),glass);
        Quad("Rear window",new Vector3(.70f,1.50f,-.80f),new Vector3(-.70f,1.50f,-.80f),new Vector3(-.81f,1.03f,-1.28f),new Vector3(.81f,1.03f,-1.28f),glass);
        foreach(float sign in new[]{-1f,1f}) {
            SideWindow(sign,-.77f,-.17f,"Rear side window");
            SideWindow(sign,-.10f,.44f,"Front side window");
            // Quarter panes complete the front and rear slopes.
            Quad("Front quarter pane",new Vector3(sign*.73f,1.46f,.46f),new Vector3(sign*.845f,1.03f,1.08f),new Vector3(sign*.845f,1.03f,.46f),new Vector3(sign*.73f,1.46f,.46f),glass);
            foreach(float z in new[]{-1.40f,1.4f}) {
                Torus("Road tyre "+sign+" "+z,new Vector3(sign*.91f,.39f,z),.29f,.105f,rubber);
                Disc("Wheel rim "+sign+" "+z,new Vector3(sign*1.015f,.39f,z),.23f,.025f,chrome);
                Disc("Wheel hub "+sign+" "+z,new Vector3(sign*1.045f,.39f,z),.075f,.025f,dark);
                for(int spoke=0;spoke<8;spoke++) {
                    float a=spoke*Mathf.PI/4;
                    var part=Box("Alloy spoke",new Vector3(sign*1.045f,.39f+Mathf.Sin(a)*.145f,z+Mathf.Cos(a)*.145f),new Vector3(.025f,.045f,.18f),dark);
                    part.transform.localRotation=Quaternion.Euler(-spoke*45,0,0);
                }
            }
            Box("Lower sill",new Vector3(sign*.94f,.4f,0),new Vector3(.045f,.09f,2.15f),dark);
            foreach(float z in new[]{-.67f,.42f}) Box("Recessed door handle",new Vector3(sign*.945f,.91f,z),new Vector3(.035f,.045f,.19f),chrome);
            Box("Side mirror stalk",new Vector3(sign*.94f,1.08f,.88f),new Vector3(.18f,.035f,.045f),dark);
            Box("Side mirror housing",new Vector3(sign*1.05f,1.12f,.85f),new Vector3(.18f,.12f,.24f),paint);
            Box("Mirror face",new Vector3(sign*1.05f,1.12f,.72f),new Vector3(.15f,.085f,.012f),chrome);
            foreach(float z in new[]{-.14f,1.13f,-1.27f}) Box("Door seam",new Vector3(sign*.945f,.69f,z),new Vector3(.007f,.38f,.008f),dark);
            Box("Headlight",new Vector3(sign*.61f,.74f,2.19f),new Vector3(.43f,.16f,.06f),white);
            Box("Rear lamp",new Vector3(sign*.64f,.78f,-2.19f),new Vector3(.42f,.14f,.06f),red);
        }
        Box("Front intake",new Vector3(0,.64f,2.23f),new Vector3(.72f,.19f,.045f),dark);
        for(int i=0;i<5;i++) Box("Intake slat",new Vector3(0,.57f+i*.035f,2.259f),new Vector3(.68f,.009f,.015f),chrome);
        foreach(float z in new[]{-2.23f,2.23f}) Box("Bumper trim",new Vector3(0,.43f,z),new Vector3(1.63f,.065f,.05f),dark);
        Box("Rear registration plate",new Vector3(0,.70f,-2.28f),new Vector3(.42f,.11f,.018f),white);
        Box("Front registration plate",new Vector3(0,.43f,2.28f),new Vector3(.42f,.11f,.018f),white);
        for(int i=0;i<2;i++) {
            var wiper=Box("Windscreen wiper",new Vector3(-.34f+i*.64f,1.09f,1.045f),new Vector3(.5f,.014f,.014f),dark);
            wiper.transform.localRotation=Quaternion.Euler(0,0,8);
        }
        var c=root.AddComponent<BoxCollider>(); c.center=new Vector3(0,.75f,0); c.size=new Vector3(1.9f,1.5f,4.5f);
        PrefabUtility.SaveAsPrefabAsset(root,"Assets/Resources/HarbourArt/Sedan.prefab");
        UnityEngine.Object.DestroyImmediate(root); AssetDatabase.SaveAssets();
        Debug.Log("HARBOUR_VEHICLE_OK: original multi-part sedan mesh");
    }

    static Material Mat(string name,Color color,float metallic,float smooth) {
        string path=Folder+name+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m) { m=new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(m,path); }
        m.color=color; m.SetFloat("_Metallic",metallic); m.SetFloat("_Glossiness",smooth); EditorUtility.SetDirty(m); return m;
    }
    static void MeshPart(string name,List<Vector3> vertices,List<int> triangles,Material material) {
        var mesh=new Mesh{name=name}; mesh.SetVertices(vertices); mesh.SetTriangles(triangles,0);
        var uvs=new Vector2[vertices.Count]; for(int i=0;i<uvs.Length;i++) uvs[i]=new Vector2(vertices[i].x,vertices[i].z);
        mesh.uv=uvs; mesh.RecalculateNormals(); mesh.RecalculateBounds();
        string path=Folder+name.Replace("/","_")+".asset";
        var saved=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if(saved) { EditorUtility.CopySerialized(mesh,saved); UnityEngine.Object.DestroyImmediate(mesh); mesh=saved; }
        else AssetDatabase.CreateAsset(mesh,path);
        var o=new GameObject(name); o.transform.SetParent(root.transform,false);
        o.AddComponent<MeshFilter>().sharedMesh=mesh; o.AddComponent<MeshRenderer>().sharedMaterial=material;
    }
    static void Loft(string name,List<Vector3[]> rings,Material material) {
        var v=new List<Vector3>(); var t=new List<int>(); int count=rings[0].Length;
        foreach(var ring in rings) v.AddRange(ring);
        for(int r=0;r<rings.Count-1;r++) for(int i=0;i<count;i++) {
            int a=r*count+i,b=r*count+(i+1)%count,c=b+count,d=a+count;
            t.AddRange(new[]{a,b,c,a,c,d});
        }
        for(int i=1;i<count-1;i++) {
            t.AddRange(new[]{0,i+1,i}); int end=(rings.Count-1)*count; t.AddRange(new[]{end,end+i,end+i+1});
        }
        MeshPart(name,v,t,material);
    }
    static void Quad(string name,Vector3 a,Vector3 b,Vector3 c,Vector3 d,Material material) {
        // Windows are double-sided meshes; no transparent sorting or interior artifacts.
        MeshPart(name+" "+root.transform.childCount,new List<Vector3>{a,b,c,d,a,b,c,d},new List<int>{0,1,2,0,2,3,6,5,4,7,6,4},material);
    }
    static void SideWindow(float sign,float rear,float front,string name) {
        Quad(name,new Vector3(sign*.735f,1.46f,rear),new Vector3(sign*.735f,1.46f,front),
            new Vector3(sign*.86f,1.025f,front),new Vector3(sign*.86f,1.025f,rear),glass);
    }
    static GameObject Box(string name,Vector3 p,Vector3 scale,Material material) {
        var o=GameObject.CreatePrimitive(PrimitiveType.Cube); o.name=name; o.transform.SetParent(root.transform,false);
        o.transform.localPosition=p; o.transform.localScale=scale; o.GetComponent<Renderer>().sharedMaterial=material;
        UnityEngine.Object.DestroyImmediate(o.GetComponent<Collider>()); return o;
    }
    static void Disc(string name,Vector3 p,float radius,float width,Material material) {
        var o=GameObject.CreatePrimitive(PrimitiveType.Cylinder); o.name=name; o.transform.SetParent(root.transform,false);
        o.transform.localPosition=p; o.transform.localRotation=Quaternion.Euler(0,0,90);
        o.transform.localScale=new Vector3(radius*2,width,radius*2); o.GetComponent<Renderer>().sharedMaterial=material;
        UnityEngine.Object.DestroyImmediate(o.GetComponent<Collider>());
    }
    static void Torus(string name,Vector3 p,float radius,float tube,Material material) {
        var v=new List<Vector3>(); var t=new List<int>(); const int segments=40,sides=12;
        for(int i=0;i<segments;i++) for(int j=0;j<sides;j++) {
            float a=i*Mathf.PI*2/segments,b=j*Mathf.PI*2/sides;
            float r=radius+tube*Mathf.Cos(b);
            v.Add(p+new Vector3(tube*Mathf.Sin(b),Mathf.Sin(a)*r,Mathf.Cos(a)*r));
            int n=(i+1)%segments,m=(j+1)%sides;
            t.AddRange(new[]{i*sides+j,n*sides+m,n*sides+j,i*sides+j,i*sides+m,n*sides+m});
        }
        MeshPart(name,v,t,material);
    }
}
