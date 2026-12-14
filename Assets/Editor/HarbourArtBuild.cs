using System;
using System.IO;
using UnityEditor;
using UnityEngine;

// Converts source FBX/PBR files into built-in-renderer assets. No runtime downloads.
public static class HarbourArtBuild {
    const string Source = "Assets/Art/Harbour/";
    const string Output = "Assets/Resources/HarbourArt/";

    [MenuItem("Harbour/Rebuild environment art")]
    public static void Build() {
        Directory.CreateDirectory(Output);
        AssetDatabase.Refresh();
        Surface("Asphalt", "asphalt_02", new Color(.38f,.43f,.47f), .75f, .38f);
        Surface("Concrete", "concrete_wall_004", new Color(.62f,.66f,.67f), .32f, .38f);
        Surface("Steel", "rusty_corrugated_iron", new Color(.42f,.53f,.55f), .5f, .65f);
        Prop("Drum", "Barrel_01");
        Prop("Crate", "wooden_crate_02");
        Prop("Barrier", "concrete_road_barrier");
        AssetDatabase.SaveAssets();
        Debug.Log("HARBOUR_ART_OK: 3 textured FBX prefabs and 3 world surface materials");
    }

    static Texture2D Texture(string id, string channel) {
        string path=Source+id+"/"+channel+".jpg";
        if(!File.Exists(path)) return null;
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType=channel=="normal"?TextureImporterType.NormalMap:TextureImporterType.Default;
        importer.sRGBTexture=channel=="albedo";
        importer.maxTextureSize=1024; importer.mipmapEnabled=true; importer.anisoLevel=8;
        importer.textureCompression=TextureImporterCompression.CompressedHQ;
        importer.wrapMode=TextureWrapMode.Repeat;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static Material Material(string name, Shader shader) {
        if(!shader) throw new Exception("Missing art shader: "+name);
        string path=Output+name+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m) { m=new Material(shader); AssetDatabase.CreateAsset(m,path); }
        m.shader=shader; return m;
    }

    static void Surface(string name,string id,Color tint,float wet,float scale) {
        var m=Material(name,Shader.Find("Harbour/WorldSurface"));
        m.SetColor("_Color",tint); m.SetFloat("_Scale",scale); m.SetFloat("_Wetness",wet);
        m.SetTexture("_MainTex",Texture(id,"albedo"));
        m.SetTexture("_BumpMap",Texture(id,"normal"));
        m.SetTexture("_Roughness",Texture(id,"roughness"));
        m.SetTexture("_OcclusionMap",Texture(id,"ao"));
        EditorUtility.SetDirty(m);
    }

    static void Prop(string name,string id) {
        string path=Source+id+"/"+id+".fbx";
        var importer=(ModelImporter)AssetImporter.GetAtPath(path);
        importer.materialImportMode=ModelImporterMaterialImportMode.None;
        importer.importAnimation=false; importer.isReadable=false;
        importer.SaveAndReimport();
        var source=AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if(!source) throw new Exception("Missing FBX: "+path);
        var m=Material(name,Shader.Find("Standard"));
        m.color=Color.white;
        m.mainTexture=Texture(id,"albedo");
        m.SetTexture("_BumpMap",Texture(id,"normal")); m.EnableKeyword("_NORMALMAP");
        m.SetTexture("_OcclusionMap",Texture(id,"ao"));
        // Standard expects smoothness in metallic alpha; Poly Haven supplies roughness.
        Texture2D rough=Texture(id,"roughness"), metal=Texture(id,"metal");
        string packedPath=Output+name+"_metal_smooth.png";
        var roughPixels=Readable(rough); var metalPixels=Readable(metal);
        int width=rough.width,height=rough.height;
        var packed=new Texture2D(width,height,TextureFormat.RGBA32,false,true);
        var pixels=new Color[width*height];
        for(int i=0;i<pixels.Length;i++) {
            float metallic=metalPixels!=null?metalPixels[i].r:0;
            pixels[i]=new Color(metallic,metallic,metallic,1-roughPixels[i].r);
        }
        packed.SetPixels(pixels); packed.Apply(); File.WriteAllBytes(packedPath,packed.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(packed); AssetDatabase.ImportAsset(packedPath);
        var packedImporter=(TextureImporter)AssetImporter.GetAtPath(packedPath);
        packedImporter.sRGBTexture=false; packedImporter.SaveAndReimport();
        m.SetTexture("_MetallicGlossMap",AssetDatabase.LoadAssetAtPath<Texture2D>(packedPath));
        m.EnableKeyword("_METALLICGLOSSMAP"); m.SetFloat("_GlossMapScale",.85f);
        EditorUtility.SetDirty(m);
        var go=new GameObject(name); var mesh=UnityEngine.Object.Instantiate(source,go.transform);
        mesh.name="Authored FBX mesh";
        // The scan FBX contains six overlapping LOD meshes. Use its medium detail mesh.
        if(id=="concrete_road_barrier") {
            foreach(var lod in go.GetComponentsInChildren<LODGroup>()) UnityEngine.Object.DestroyImmediate(lod);
            foreach(var r in go.GetComponentsInChildren<Renderer>())
                if(!r.name.EndsWith("_LOD2",StringComparison.Ordinal)) UnityEngine.Object.DestroyImmediate(r.gameObject);
        }
        var renderers=go.GetComponentsInChildren<Renderer>();
        if(renderers.Length==0) throw new Exception("Empty model: "+id);
        Bounds bounds=renderers[0].bounds;
        foreach(var r in renderers) {
            bounds.Encapsulate(r.bounds);
            var materials=new Material[r.sharedMaterials.Length];
            for(int i=0;i<materials.Length;i++) materials[i]=m;
            r.sharedMaterials=materials;
        }
        // Store a metre-sized, ground-centred prefab; the scene supplies its final dimensions.
        if(bounds.size.x<.001f || bounds.size.y<.001f || bounds.size.z<.001f)
            throw new Exception("Invalid mesh bounds: "+id);
        mesh.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
        var normalized=new GameObject("Normalized "+name);
        go.transform.SetParent(normalized.transform,false);
        go.transform.localScale=new Vector3(1/bounds.size.x,1/bounds.size.y,1/bounds.size.z);
        var collider=normalized.AddComponent<BoxCollider>();
        collider.center=Vector3.up*.5f; collider.size=Vector3.one;
        PrefabUtility.SaveAsPrefabAsset(normalized,Output+name+".prefab");
        Debug.Log("ART_MODEL "+id+" source bounds="+bounds.size+" renderers="+renderers.Length);
        UnityEngine.Object.DestroyImmediate(normalized);
    }

    static Color[] Readable(Texture2D texture) {
        if(!texture) return null;
        // Decode the source on the CPU so batchmode -nographics also packs correct maps.
        var copy=new Texture2D(2,2,TextureFormat.RGBA32,false,true);
        copy.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(texture)));
        var pixels=copy.GetPixels(); UnityEngine.Object.DestroyImmediate(copy); return pixels;
    }
}
