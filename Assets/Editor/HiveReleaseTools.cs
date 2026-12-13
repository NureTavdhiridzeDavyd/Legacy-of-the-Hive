using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor-only helper. It never runs a build or changes scenes automatically.
public static class HiveReleaseTools
{
    private static readonly string[] Scenes={"Assets/Scenes/Loading.unity","Assets/Scenes/MainGame.unity"};
    private static readonly string[] Sprites={"Guardian","GuardianAlt","Arcanist","ArcanistAlt","Shadow","ShadowAlt","CorruptedGuardian","Stalker","Beetle","Caster","Queen","Sentinel","King","Temple","Forest","Frost","Pillar","Tree","ForestRock","IceWall","Rune","Poison","IcePatch","EnergySlash","MagicOrb","ThrowingBlade","HealthPickup"};
    [MenuItem("Hive/Open Game Menu")]
    public static void OpenGame()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene(Scenes[0]);
    }
    [MenuItem("Hive/Validate Project")]
    public static void ValidateMenu()
    {
        if(ValidateAssets())EditorUtility.DisplayDialog("Legacy of the Hive","Asset and build-scene checks passed. This does not replace Play Mode or Windows testing.","OK");
        else EditorUtility.DisplayDialog("Legacy of the Hive","Validation failed. See the Console for details.","OK");
    }
    private static bool ValidateAssets()
    {
        bool ok=true;
        foreach(string scene in Scenes)
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(scene)==null){Debug.LogError("Missing scene: "+scene);ok=false;}
        var buildScenes=Array.FindAll(EditorBuildSettings.scenes,s=>s.enabled);
        if(buildScenes.Length!=2||buildScenes[0].path!=Scenes[0]||buildScenes[1].path!=Scenes[1]){Debug.LogError("Enabled build scenes must be Loading followed by MainGame.");ok=false;}
        foreach(string name in Sprites)
            if(AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/HiveArt/"+name+".png")==null){Debug.LogError("Sprite failed to import: "+name);ok=false;}
        GameObject enemy=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemy.prefab");
        if(enemy==null||enemy.GetComponent<EnemyHealth>()==null||enemy.GetComponent<EnemyMovement>()==null||enemy.GetComponent<Rigidbody2D>()==null){Debug.LogError("Enemy prefab is incomplete.");ok=false;}
        GameObject projectile=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Projectile.prefab");
        if(projectile==null||projectile.GetComponent<Projectile>()==null||projectile.GetComponent<Collider2D>()==null){Debug.LogError("Projectile prefab is incomplete.");ok=false;}
        GameObject explosion=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/AmberExplosion.prefab");
        if(explosion==null||explosion.GetComponent<ExplosionEffect>()==null){Debug.LogError("Explosion prefab is incomplete.");ok=false;}
        if(ok)Debug.Log("Hive: required scenes, sprites and prefab components passed validation.");
        return ok;
    }
    [MenuItem("Hive/Build Windows x64")]
    public static void BuildWindows()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode){Debug.LogWarning("Stop Play Mode before building.");return;}
        if(!ValidateAssets()||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,BuildTarget.StandaloneWindows64))
        {EditorUtility.DisplayDialog("Missing build module","Install Windows Build Support for this Unity version in Unity Hub.","OK");return;}
        string location=Path.GetFullPath("Builds/Windows/LegacyOfTheHive.exe");Directory.CreateDirectory(Path.GetDirectoryName(location));
        BuildPlayerOptions options=new BuildPlayerOptions{scenes=Scenes,locationPathName=location,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None};
        BuildReport report=BuildPipeline.BuildPlayer(options);
        if(report.summary.result==BuildResult.Succeeded){Debug.Log("Windows build: "+location);EditorUtility.RevealInFinder(location);}
        else Debug.LogError("Windows build failed: "+report.summary.result);
    }
}
