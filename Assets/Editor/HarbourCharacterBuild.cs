using System;
using System.IO;
using System.Linq;
using Harbour;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class HarbourCharacterBuild {
    const string Source="Assets/Art/Characters/";
    const string Output="Assets/Resources/HarbourCharacters/";

    [MenuItem("Harbour/Rebuild characters")]
    public static void Build() {
        Directory.CreateDirectory(Output); AssetDatabase.Refresh();
        foreach(string path in Directory.GetFiles(Source,"*.png",SearchOption.AllDirectories)) {
            var t=(TextureImporter)AssetImporter.GetAtPath(path);
            bool normal=path.Contains("_normal");
            t.textureType=normal?TextureImporterType.NormalMap:TextureImporterType.Default;
            t.sRGBTexture=!normal; t.maxTextureSize=1024; t.mipmapEnabled=true;
            t.alphaIsTransparency=path.Contains("opacity");
            t.textureCompression=TextureImporterCompression.CompressedHQ;
            t.anisoLevel=4; t.SaveAndReimport();
        }
        foreach(string path in Directory.GetFiles(Source,"*.fbx",SearchOption.AllDirectories)) {
            var importer=(ModelImporter)AssetImporter.GetAtPath(path);
            importer.animationType=ModelImporterAnimationType.Human;
            importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importAnimation=path.Contains("Animations");
            importer.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;
            importer.optimizeGameObjects=false;
            importer.SaveAndReimport();
            if(importer.importAnimation) {
                var clips=importer.defaultClipAnimations;
                foreach(var clip in clips) {
                    clip.loopTime=true; clip.loopPose=true;
                    clip.lockRootRotation=true; clip.lockRootHeightY=true; clip.lockRootPositionXZ=true;
                    clip.keepOriginalOrientation=true; clip.keepOriginalPositionY=true;
                }
                importer.clipAnimations=clips; importer.SaveAndReimport();
            }
        }
        AnimationClip idle=Clip("Idle"),walk=Clip("Walk"),run=Clip("Run"),femaleIdle=Clip("FemaleIdle");
        var locomotion=Controller("Locomotion",idle,walk,run);
        var female=Controller("FemaleLocomotion",femaleIdle,walk,run);
        Character("Arjun","Male_Adult_17",1.8f,locomotion);
        Character("Meera","Female_Adult_07",1.68f,female);
        Character("Dev","Business_Male_06",1.79f,locomotion);
        Character("Raghav","Male_Adult_11",1.85f,locomotion);
        AssetDatabase.SaveAssets();
        Debug.Log("HARBOUR_CHARACTERS_OK: four skinned humanoids, idle/walk/run controllers");
    }

    static AnimationClip Clip(string name) {
        var clip=AssetDatabase.LoadAllAssetsAtPath(Source+"Animations/"+name+".fbx")
            .OfType<AnimationClip>().FirstOrDefault(c=>!c.name.StartsWith("__preview__"));
        if(!clip || !clip.humanMotion) throw new Exception("Missing humanoid motion: "+name);
        Debug.Log("CHARACTER_CLIP "+name+" length="+clip.length); return clip;
    }

    static AnimatorController Controller(string name,AnimationClip idle,AnimationClip walk,AnimationClip run) {
        string path=Output+name+".controller";
        var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if(!controller) controller=AnimatorController.CreateAnimatorControllerAtPath(path);
        foreach(var layer in controller.layers) foreach(var state in layer.stateMachine.states) layer.stateMachine.RemoveState(state.state);
        foreach(var obj in AssetDatabase.LoadAllAssetsAtPath(path)) if(obj is BlendTree) UnityEngine.Object.DestroyImmediate(obj,true);
        controller.parameters=new[]{new AnimatorControllerParameter{name="Speed",type=AnimatorControllerParameterType.Float}};
        var tree=new BlendTree{name="Idle / Walk / Run",blendParameter="Speed",blendType=BlendTreeType.Simple1D,useAutomaticThresholds=false};
        AssetDatabase.AddObjectToAsset(tree,path);
        tree.AddChild(idle,0); tree.AddChild(walk,3.4f); tree.AddChild(run,5.7f);
        var stateNew=controller.layers[0].stateMachine.AddState("Locomotion");
        stateNew.motion=tree; controller.layers[0].stateMachine.defaultState=stateNew;
        EditorUtility.SetDirty(controller); return controller;
    }

    static void Character(string name,string id,float height,RuntimeAnimatorController controller) {
        var source=AssetDatabase.LoadAssetAtPath<GameObject>(Source+id+"/"+id+".fbx");
        var go=UnityEngine.Object.Instantiate(source); go.name=name+" model";
        var animator=go.GetComponent<Animator>();
        if(!animator || !animator.avatar || !animator.avatar.isValid || !animator.avatar.isHuman)
            throw new Exception("Invalid humanoid avatar: "+id);
        animator.runtimeAnimatorController=controller; animator.applyRootMotion=false;
        animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        var renderers=go.GetComponentsInChildren<SkinnedMeshRenderer>();
        if(renderers.Length==0) throw new Exception("No skinned mesh: "+id);
        Bounds bounds=renderers[0].bounds;
        foreach(var r in renderers) {
            bounds.Encapsulate(r.bounds); r.updateWhenOffscreen=true;
            var materials=r.sharedMaterials;
            for(int i=0;i<materials.Length;i++) {
                string label=materials[i]?materials[i].name:"body";
                string channel=label.ToLowerInvariant().Contains("opacity")?"opacity":label.ToLowerInvariant().Contains("head")?"head":"body";
                materials[i]=CharacterMaterial(id,channel);
                Debug.Log("CHARACTER_MATERIAL "+name+" "+label+" -> "+channel);
            }
            r.sharedMaterials=materials;
        }
        go.transform.localScale*=height/bounds.size.y;
        go.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z)*(height/bounds.size.y);
        var wrapper=new GameObject(name);
        go.transform.SetParent(wrapper.transform,true);
        wrapper.AddComponent<HarbourActor>();
        PrefabUtility.SaveAsPrefabAsset(wrapper,Output+name+".prefab");
        Debug.Log("CHARACTER_MODEL "+name+" source bounds="+bounds.size+" bones="+renderers[0].bones.Length);
        UnityEngine.Object.DestroyImmediate(wrapper);
    }

    static Material CharacterMaterial(string id,string channel) {
        string path=Output+id+"_"+channel+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m) { m=new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(m,path); }
        string folder=Source+id+"/Textures";
        string color=Directory.GetFiles(folder,"*_"+channel+"_color.png").FirstOrDefault();
        if(color==null) throw new Exception("Missing character texture: "+id+" "+channel);
        m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(color);
        if(id=="Male_Adult_17" && channel=="body") m.mainTexture=InvestigatorWardrobe(color);
        m.color=Color.white; m.SetFloat("_Glossiness",channel=="head"?.28f:.18f);
        string normal=Directory.GetFiles(folder,"*_"+channel+"_normal.png").FirstOrDefault();
        if(normal!=null) { m.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(normal)); m.EnableKeyword("_NORMALMAP"); }
        if(channel=="opacity") {
            m.SetFloat("_Mode",1); m.SetInt("_SrcBlend",1); m.SetInt("_DstBlend",0);
            m.SetInt("_ZWrite",1); m.SetFloat("_Cutoff",.45f);
            m.EnableKeyword("_ALPHATEST_ON"); m.SetOverrideTag("RenderType","TransparentCutout"); m.renderQueue=2450;
        }
        EditorUtility.SetDirty(m); return m;
    }

    static Texture2D InvestigatorWardrobe(string source) {
        // Preserve skin, jeans and fabric detail while changing the bright blue jacket to charcoal.
        var texture=new Texture2D(2,2,TextureFormat.RGBA32,false);
        texture.LoadImage(File.ReadAllBytes(source)); var pixels=texture.GetPixels();
        for(int i=0;i<pixels.Length;i++) {
            Color.RGBToHSV(pixels[i],out float hue,out float saturation,out float value);
            if(hue>.52f && hue<.75f && saturation>.45f) {
                float blend=Mathf.SmoothStep(0,1,(saturation-.45f)/.2f);
                pixels[i]=Color.Lerp(pixels[i],new Color(value*.16f,value*.20f,value*.23f,pixels[i].a),blend);
            }
        }
        texture.SetPixels(pixels); texture.Apply(); string path=Output+"InvestigatorJacket.png";
        File.WriteAllBytes(path,texture.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path);
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
}
