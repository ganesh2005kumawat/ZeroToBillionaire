using System.IO;
using UnityEngine;
public static class SaveSystem
{
    static string SavePath => Path.Combine(Application.persistentDataPath, "ztb_save.json");
    public static void Save(GameData d) { try { File.WriteAllText(SavePath, JsonUtility.ToJson(d, true)); } catch (System.Exception e) { Debug.LogError(e); } }
    public static GameData Load() { try { if (File.Exists(SavePath)) return JsonUtility.FromJson<GameData>(File.ReadAllText(SavePath)); } catch (System.Exception e) { Debug.LogError(e); } return new GameData(); }
}
