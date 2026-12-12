using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;
using System.IO;

public static class CreateBushTilemap
{
    [MenuItem("Maze Quest/Create Bush Tilemap From Selected Sprites")]
    private static void Create()
    {
        Object[] selected = Selection.GetFiltered(typeof(Sprite), SelectionMode.Assets);
        if (selected.Length == 0)
        {
            EditorUtility.DisplayDialog("Bush Tilemap", "First slice the bush PNG into Sprites, then select those Sprite assets in the Project window.", "OK");
            return;
        }

        const string root = "Assets/MazeQuestBushTiles";
        const string tileFolder = root + "/Tiles";
        EnsureFolder("Assets", "MazeQuestBushTiles");
        EnsureFolder(root, "Tiles");
        EnsureFolder(root, "Prefabs");

        foreach (Object obj in selected)
        {
            Sprite sprite = obj as Sprite;
            if (sprite == null) continue;
            string safeName = MakeSafe(sprite.name);
            string tilePath = tileFolder + "/" + safeName + ".asset";
            Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(tilePath);
            if (tile == null)
            {
                tile = ScriptableObject.CreateInstance<Tile>();
                tile.sprite = sprite;
                tile.colliderType = Tile.ColliderType.Sprite;
                AssetDatabase.CreateAsset(tile, tilePath);
            }
            else tile.sprite = sprite;
        }

        GameObject gridObject = new GameObject("Bush Tilemap Grid", typeof(Grid));
        GameObject mapObject = new GameObject("Bush Walls", typeof(Tilemap), typeof(TilemapRenderer));
        mapObject.transform.SetParent(gridObject.transform, false);
        Tilemap map = mapObject.GetComponent<Tilemap>();
        map.tileAnchor = new Vector3(0.5f, 0.5f, 0f);
        mapObject.GetComponent<TilemapRenderer>().sortOrder = TilemapRenderer.SortOrder.TopRight;

        string prefabPath = root + "/Prefabs/BushTilemap.prefab";
        PrefabUtility.SaveAsPrefabAsset(gridObject, prefabPath);
        Object.DestroyImmediate(gridObject);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Bush Tilemap Created", "Created tile assets and a blank BushTilemap prefab in Assets/MazeQuestBushTiles. Drag the prefab into your scene, then paint using the Tile Palette.", "Great!");
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
    }

    private static void EnsureFolder(string parent, string name)
    {
        string path = parent + "/" + name;
        if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, name);
    }

    private static string MakeSafe(string value)
    {
        foreach (char c in Path.GetInvalidFileNameChars()) value = value.Replace(c, '_');
        return value.Replace('/', '_').Replace('\\', '_');
    }
}
