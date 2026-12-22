using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Builds a standalone x86_64 Linux player of VOID KNIGHT into Builds/Linux, regenerating the scene first if the committed
/// one predates the current builder. From the menu (Hack &amp; Slash > Build Linux Player) or headless:
/// <code>Unity -batchmode -nographics -buildTarget StandaloneLinux64 -projectPath . -executeMethod LinuxBuild.BuildFromCommandLine</code>
/// CI may override the output file with <c>-customBuildPath</c> (GameCI passes it).
/// </summary>
public static class LinuxBuild
{
    const string ScenePath = "Assets/HackAndSlash/Scenes/VoidArena.unity";
    const string ProductName = "Void Knight";
    const string DefaultOutPath = "Builds/Linux/VoidKnight.x86_64";

    [MenuItem("Hack & Slash/Build Linux Player", priority = 41)]
    public static void BuildFromMenu()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (Run(DefaultOutPath)) EditorUtility.RevealInFinder(DefaultOutPath);
    }

    public static void BuildFromCommandLine()
    {
        bool ok;
        try { ok = Run(Argument("-customBuildPath") ?? DefaultOutPath); }
        catch (Exception e) { Debug.LogException(e); ok = false; }
        EditorApplication.Exit(ok ? 0 : 1);
    }

    static string Argument(string name)
    {
        var args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, name);
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }

    static bool Run(string outPath)
    {
        if (HackSlashBuilder.IsStale())
        {
            Debug.Log("[LinuxBuild] Scene is stale; rebuilding it before the player build.");
            HackSlashBuilder.Build();
        }

        // the project still carries the template's product name: name the app after the game for this build only
        string oldName = PlayerSettings.productName;
        PlayerSettings.productName = ProductName;
        try
        {
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = outPath,
                target = BuildTarget.StandaloneLinux64,
                options = BuildOptions.None,
            });
            var s = report.summary;
            Debug.Log("[LinuxBuild] " + s.result + ": " + outPath + " (" + (s.totalSize / (1024 * 1024)) + " MB, " +
                      s.totalErrors + " errors, " + s.totalWarnings + " warnings, " + s.totalTime.TotalSeconds.ToString("F0") + " s)");
            return s.result == BuildResult.Succeeded;
        }
        finally
        {
            PlayerSettings.productName = oldName;
        }
    }
}
