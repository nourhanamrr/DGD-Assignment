using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class CombatIntegrationBuilder
{
    const string Source = "Assets/Scenes/FullMap.unity";
    const string Target = "Assets/Nourhan_Combat/Scenes/FullMap_Integrated.unity";
    [MenuItem("Tools/Nourhan/Build Integrated Combat")]
    public static void Build()
    {
        if (EditorApplication.isPlaying) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Target) != null)
        { Debug.LogWarning("Integrated scene already exists. Open it instead; original scene was not changed."); EditorSceneManager.OpenScene(Target); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var walker = Load("SlowWalker"); var lunger = Load("Lunger"); var shadow = Load("SpawnShadow"); var projectile = Load("HopeProjectile");
        if (walker == null || lunger == null || shadow == null || projectile == null) { Debug.LogError("Copy Nourhan's prefabs first."); return; }
        if (!AssetDatabase.CopyAsset(Source,Target)) { Debug.LogError("Cannot copy FullMap scene."); return; }
        var scene = EditorSceneManager.OpenScene(Target);
        var mia = Object.FindFirstObjectByType<MiaController>();
        var floor = GameObject.Find("CombatFloor"); var door = GameObject.Find("CombatDoor"); var zone = GameObject.Find("CombatRoomZone");
        if (mia == null || floor == null || door == null || zone == null) { Debug.LogError("Expected Mia and combat room objects were not found. Original scene remains unchanged."); return; }
        var combatZone = zone.GetComponent<CameraZone>();
        var root = new GameObject("Nourhan - Final Combat");
        var room = root.AddComponent<CombatRoomIntegration>();
        room.mia = mia; room.roomFloor = floor.GetComponent<Renderer>(); room.entrance = door.transform; room.roomCamera = combatZone.zoneCamera;
        room.health = mia.GetComponent<MiaHealth>(); if (room.health == null) room.health = mia.gameObject.AddComponent<MiaHealth>();
        room.walkers = Pool(root.transform,"WalkerPool",walker); room.lungers = Pool(root.transform,"LungerPool",lunger);
        room.shadowPrefab = shadow; room.projectilePrefab = projectile;
        if (Object.FindFirstObjectByType<CameraManager>() == null)
        { var camera = root.AddComponent<IntegratedCameraZones>(); camera.mia = mia; camera.combatZone = combatZone; camera.combatCamera = combatZone.zoneCamera; }
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = root;
        Debug.Log("Integrated scene saved. Zeina's original FullMap is unchanged. F8 shortcut is available only if Testing Shortcut is enabled on the combat component.");
    }
    static GameObject Load(string name) { return AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Nourhan_Combat/Prefabs/"+name+".prefab"); }
    static EnemyPool Pool(Transform parent,string name,GameObject prefab)
    { var obj = new GameObject(name); obj.transform.SetParent(parent); var pool = obj.AddComponent<EnemyPool>(); pool.enemyPrefab = prefab.GetComponent<WaveEnemy>(); return pool; }
}
