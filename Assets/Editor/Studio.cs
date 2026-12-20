using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.IO;
using RuneSmash;

public static class Studio
{
    const string Main = "Assets/RuneSmash.unity";
    public static void Setup()
    {
        const string pipeline = "Assets/Diorama.asset";
        var rp=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipeline);
        if(!rp){
            var renderer=ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer,"Assets/Forward.asset");
            rp=UniversalRenderPipelineAsset.Create(renderer);
            rp.msaaSampleCount=4;
            AssetDatabase.CreateAsset(rp,pipeline);
        }
        GraphicsSettings.defaultRenderPipeline=rp;
        if(!AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/Paint.mat"))
            AssetDatabase.CreateAsset(new Material(Shader.Find("Universal Render Pipeline/Lit")),"Assets/Resources/Paint.mat");
        PlayerSettings.productName="Rune Smash 3D";
        PlayerSettings.companyName="Rune Forge";
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth=1440;
        PlayerSettings.defaultScreenHeight=900;
        PlayerSettings.runInBackground=true;
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        // Keep the linear fog shader variant when Unity strips unused player variants.
        RenderSettings.fog=true;
        RenderSettings.fogMode=FogMode.Linear;
        RenderSettings.fogStartDistance=86;
        RenderSettings.fogEndDistance=182;
        var entry = new GameObject("Rune Smash");
        var type = System.Type.GetType("RuneSmash.Diorama, Assembly-CSharp");
        if(type!=null)entry.AddComponent(type);
        EditorSceneManager.SaveScene(scene,Main);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Main,true)};
        AssetDatabase.SaveAssets();
        Debug.Log("RUNE_SETUP_OK");
    }

    public static void Smoke()
    {
        Setup();
        SessionState.SetBool("RuneSmoke",true);
        EditorApplication.EnterPlaymode();
    }
    public static void Build()
    {
        Setup();
        var result=BuildPipeline.BuildPlayer(new[]{Main},"Build/RuneSmash.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(result.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new System.Exception(result.summary.result.ToString());
    }
}
