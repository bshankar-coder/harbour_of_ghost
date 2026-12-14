using System;
using System.IO;
using Harbour;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class PrototypeBuild {
    [MenuItem("Harbour/Build Windows prototype")]
    public static void Build() {
        HarbourArtBuild.Build();
        HarbourCharacterBuild.Build();
        HarbourVehicleBuild.Build();
        ValidateStory();
        Directory.CreateDirectory("Assets/Scenes");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        new GameObject("Harbour of Ghosts").AddComponent<HarbourGame>();
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/Harbour.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Harbour.unity",true)};
        PlayerSettings.companyName="Karai Studio"; PlayerSettings.productName="Harbour of Ghosts";
        PlayerSettings.bundleVersion="0.1.0"; PlayerSettings.defaultScreenWidth=1440; PlayerSettings.defaultScreenHeight=900;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.resizableWindow=true; PlayerSettings.runInBackground=false;
        PlayerSettings.colorSpace=ColorSpace.Linear;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
        PlayerSettings.SetApiCompatibilityLevel(UnityEditor.Build.NamedBuildTarget.Standalone,ApiCompatibilityLevel.NET_Standard);
        var serialized=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        var input=serialized.FindProperty("activeInputHandler"); if(input!=null) { input.intValue=0; serialized.ApplyModifiedProperties(); }
        // Runtime-created materials need Standard retained in the Windows player.
        var graphics=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset")[0]);
        var shaders=graphics.FindProperty("m_AlwaysIncludedShaders");
        foreach(string shaderName in new[]{"Standard","Harbour/WorldText","Harbour/WorldSurface","Harbour/Water","Harbour/Puddle","Harbour/Rain","Harbour/Lens","Skybox/Procedural"}) {
            var shader=Shader.Find(shaderName); bool found=false;
            if(!shader) throw new Exception("Required shader not found: "+shaderName);
            for(int i=0;i<shaders.arraySize;i++) if(shaders.GetArrayElementAtIndex(i).objectReferenceValue==shader) found=true;
            if(!found) { int index=shaders.arraySize; shaders.InsertArrayElementAtIndex(index); shaders.GetArrayElementAtIndex(index).objectReferenceValue=shader; }
        }
        graphics.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
        Directory.CreateDirectory("Builds/Windows");
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=new[]{"Assets/Scenes/Harbour.unity"},locationPathName="Builds/Windows/HarbourOfGhosts.exe",
            target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development
        });
        if(report.summary.result!=BuildResult.Succeeded) throw new Exception("Windows build failed: "+report.summary.result);
        File.WriteAllText("Builds/Windows/ThirdPartyNotices.txt",
            "Harbour of Ghosts - third-party art notices\n\nMicrosoft Rocketbox Avatar Library\nhttps://github.com/microsoft/Microsoft-Rocketbox\n\n"+
            File.ReadAllText("Assets/Art/Characters/LICENSE.md")+
            "\n\nEnvironment assets: Poly Haven, CC0 1.0. Powered by Poly Haven.\nhttps://polyhaven.com/license\n"+
            "Asset names: Barrel_01, wooden_crate_02, concrete_road_barrier, asphalt_02, concrete_wall_004, rusty_corrugated_iron.\n");
        Debug.Log("HARBOUR_BUILD_OK bytes="+report.summary.totalSize);
    }
    public static void ValidateStory() {
        int checks=0;
        Action<bool,string> check=(ok,message)=>{ if(!ok) throw new Exception("Story validation failed: "+message); checks++; };
        var s=new CaseState();
        check(!s.CanPublish && !s.CanDisappear,"Fresh case cannot unlock protected endings");
        s.Add("ledger"); s.Add("tape"); s.Add("photo");
        check(!s.Add("photo") && s.evidence.Count==3,"Evidence collection is idempotent");
        check(!s.CanPublish && !s.CanDisappear,"Evidence alone cannot replace relationship choices");
        s.meeraTrust=true; s.promised=true;
        check(s.CanPublish && s.CanDisappear,"Trusted complete investigation unlocks both alternatives");
        s.threatened=true;
        check(!s.CanPublish && !s.CanDisappear,"Coercion blocks trust-dependent endings");
        s.threatened=false; s.promised=false;
        check(!s.CanPublish && s.CanDisappear,"Publication requires explicit promise");
        s.promised=true; s.evidence.Remove("ledger");
        check(!s.CanPublish && s.CanDisappear,"Escape does not require the manifest");
        s.evidence.Remove("photo"); s.Add("ledger");
        check(s.CanPublish && !s.CanDisappear,"Escape requires photograph");
        s.gateOpen=true; s.guardResolved=true; s.x=7.25f; s.health=60;
        var copy=JsonUtility.FromJson<CaseState>(JsonUtility.ToJson(s));
        check(copy.CanPublish && copy.x==7.25f && copy.health==60 && copy.guardResolved && copy.gateOpen,"Save round trip preserves progression and player state");
        Directory.CreateDirectory("Logs"); File.WriteAllText("Logs/story-validation.txt",checks+" story/save checks passed.\n");
        Debug.Log("HARBOUR_STORY_CHECKS_OK "+checks);
    }
}
