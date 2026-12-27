using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public int mode;                        // 0 easy, 1 hard
    public int[] friendship;                // index = (int)FriendID
    public List<FriendID> finishedFriends;
    public int roundNumber;
    public int currentFriend = -1;          // (int)FriendID --> -1 if none has been saved yet
    public float milkDrank;
    public int cakesAfterMilkDrank;
}

public static class SaveSystem
{
    static string FilePath => Path.Combine(Application.persistentDataPath, "savegame.json");

    public static bool HasSave() => File.Exists(FilePath);

    public static void Write(SaveData data)
    {
        File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
    }

    public static bool TryRead(out SaveData data)
    {
        data = null;
        if (!File.Exists(FilePath)) return false;
        try
        {
            data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
            // basic validation so a corrupted file can't break the game
            return data != null && data.friendship != null && data.friendship.Length == 3;
        }
        catch { return false; }
    }

    public static void Delete()
    {
        if (File.Exists(FilePath)) File.Delete(FilePath);
    }
}