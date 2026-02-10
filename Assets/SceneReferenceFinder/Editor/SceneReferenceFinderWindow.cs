using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Codice.Client.BaseCommands;

public class SceneReferenceFinderWindow : EditorWindow
{
    private Object targertObject;
    private Vector2 scrollPos;
    private List<string> results = new List<string>();

    private bool searchScenes = true;
    private bool searchPrefabs = true;

    [MenuItem("Tools/Scene Reference Finder")]

    public static void ShowWindow()
    {
        GetWindow<SceneReferenceFinderWindow>("Reference Finder");
    }

    private void OnGUI()
    {
        GUILayout.Label("Scene Reference Finder", EditorStyles.boldLabel);

        targertObject = EditorGUILayout.ObjectField(
            "Target Object",
            targertObject,
            typeof(Object),
            true
        );

        searchScenes = EditorGUILayout.Toggle("Search Scenes", searchScenes);
        searchPrefabs = EditorGUILayout.Toggle("Search Prefabs", searchPrefabs);

        if (GUILayout.Button("Find References"))
        {
            FindReferences();
        }

        GUILayout.Space(10);

        // ALWAYS OPEN SCROLLVIEW
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        if (results != null)
        {
            foreach (var r in results)
            {
                EditorGUILayout.BeginHorizontal();

                EditorGUILayout.LabelField(r);

                if (GUILayout.Button("Ping", GUILayout.Width(50)))
                {
                    string path = r.Replace("Reference found in: ", "");
                    var obj = AssetDatabase.LoadAssetAtPath<Object>(path);

                    if (obj != null)
                        EditorGUIUtility.PingObject(obj);
                }

                EditorGUILayout.EndHorizontal(); // ALWAYS CLOSE
            }
        }

        EditorGUILayout.EndScrollView(); // ALWAYS CLOSE

    }


    private void FindReferences()
    {
        results.Clear();

        if (targertObject == null)
            return;

        string targetPath = AssetDatabase.GetAssetPath(targertObject);
        string guid = AssetDatabase.AssetPathToGUID(targetPath);

        string[] allAssets = AssetDatabase.GetAllAssetPaths();
        int total = allAssets.Length;

        try
        {
            for (int i = 0; i < total; i++)
            {
                string path = allAssets[i];

                float progress = (float)i / total;
                EditorUtility.DisplayProgressBar("Scanning", path, progress);

                if (!path.StartsWith("Assets/"))
                    continue;

                bool isScene = path.EndsWith(".unity");
                bool isPrefab = path.EndsWith(".prefab");

                if ((isScene && !searchScenes) ||
                    (isPrefab && !searchPrefabs) ||
                    (!isScene && !isPrefab))
                    continue;

                string fullPath = System.IO.Path.GetFullPath(path);

                if (!System.IO.File.Exists(fullPath))
                    continue;

                try
                {
                    string content = System.IO.File.ReadAllText(fullPath);

                    if (content.Contains(guid))
                        results.Add($"Reference found in: {path}");
                }
                catch { }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }
}


