using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    // gives other scripts access to the persistent GameManager.
    public static GameManager Instance { get; private set; }
    public GameState GameState { get; private set; }

    private void Awake()
    {
        // to prevent duplicates
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        GameState = new GameState();

    }
    public void NewGame()
    {
        GameState = new GameState();
    }
    public void SaveGame(int mode)
    {
        SaveData data = new SaveData
        {
            mode = mode,
            friendship = (int[])GameState.friendship.Clone(),
            finishedFriends = new List<FriendID>(GameState.finishedFriends),
            roundNumber = GameState.roundNumber,
            currentFriend = GameState.currentCustomerData != null ? (int)GameState.currentCustomerData.friendID : -1,
            milkDrank = GameState.milkDrank,
            cakesAfterMilkDrank = GameState.cakesAfterMilkDrank
        };
        SaveSystem.Write(data);
    }

    public bool LoadGame(out int mode)
    {
        mode = 0;
        if (!SaveSystem.TryRead(out SaveData data)) return false;

        GameState = new GameState
        {
            friendship = data.friendship,
            finishedFriends = data.finishedFriends ?? new List<FriendID>(),
            roundNumber = data.roundNumber,
            milkDrank = data.milkDrank,
            cakesAfterMilkDrank = data.cakesAfterMilkDrank,
            loadedFriendId = data.currentFriend,
            currentPhase = GamePhase.Spawning
        };
        mode = data.mode;
        return true;
    }
}
