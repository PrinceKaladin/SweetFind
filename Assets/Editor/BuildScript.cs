using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System;
using System.IO;

public class BuildScript
{
    public static void PerformBuild()
    {
        // ========================
        // Список сцен
        // ========================
        string[] scenes = {
        "Assets/Scenes/menu.unity",
        "Assets/Scenes/gameplay.unity",
        "Assets/Scenes/settings.unity",
        "Assets/Scenes/end.unity",
        };

        // ========================
        // Пути к файлам сборки
        // ========================
        string aabPath = "SweetFind.aab";
        string apkPath = "SweetFind.apk";

        // ========================
        // Настройка Android Signing через переменные окружения
        // ========================
        string keystoreBase64 ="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";
        string keystorePass = "candy1";
        string keyAlias = "candy1";
        string keyPass = "candy1";

        string tempKeystorePath = null;

        if (!string.IsNullOrEmpty(keystoreBase64))
{
    // Удаляем пробелы, переносы строк и BOM
    string cleanedBase64 = keystoreBase64.Trim()
                                         .Replace("\r", "")
                                         .Replace("\n", "")
                                         .Trim('\uFEFF');

    // Создаем временный файл keystore
    tempKeystorePath = Path.Combine(Path.GetTempPath(), "TempKeystore.jks");
    File.WriteAllBytes(tempKeystorePath, Convert.FromBase64String(cleanedBase64));

    PlayerSettings.Android.useCustomKeystore = true;
    PlayerSettings.Android.keystoreName = tempKeystorePath;
    PlayerSettings.Android.keystorePass = keystorePass;
    PlayerSettings.Android.keyaliasName = keyAlias;
    PlayerSettings.Android.keyaliasPass = keyPass;

    Debug.Log("Android signing configured from Base64 keystore.");
}
        else
        {
            Debug.LogWarning("Keystore Base64 not set. APK/AAB will be unsigned.");
        }

        // ========================
        // Общие параметры сборки
        // ========================
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        // ========================
        // 1. Сборка AAB
        // ========================
        EditorUserBuildSettings.buildAppBundle = true;
        options.locationPathName = aabPath;

        Debug.Log("=== Starting AAB build to " + aabPath + " ===");
        BuildReport reportAab = BuildPipeline.BuildPlayer(options);
        if (reportAab.summary.result == BuildResult.Succeeded)
            Debug.Log("AAB build succeeded! File: " + aabPath);
        else
            Debug.LogError("AAB build failed!");

        // ========================
        // 2. Сборка APK
        // ========================
        EditorUserBuildSettings.buildAppBundle = false;
        options.locationPathName = apkPath;

        Debug.Log("=== Starting APK build to " + apkPath + " ===");
        BuildReport reportApk = BuildPipeline.BuildPlayer(options);
        if (reportApk.summary.result == BuildResult.Succeeded)
            Debug.Log("APK build succeeded! File: " + apkPath);
        else
            Debug.LogError("APK build failed!");

        Debug.Log("=== Build script finished ===");

        // ========================
        // Удаление временного keystore
        // ========================
        if (!string.IsNullOrEmpty(tempKeystorePath) && File.Exists(tempKeystorePath))
        {
            File.Delete(tempKeystorePath);
            Debug.Log("Temporary keystore deleted.");
        }
    }
}