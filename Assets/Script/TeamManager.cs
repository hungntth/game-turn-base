using System.Collections.Generic;
using UnityEngine;

public class TeamManager : MonoBehaviour
{
    public static TeamManager Instance;
    [Header("Team Settings")]
    public List<GameObject> playerTeamPrefabs = new List<GameObject>();
    public int maxTeamSize = 5;

    private void SetupSingleton()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    private bool CanAddToTeam()
    {
        return playerTeamPrefabs.Count < maxTeamSize;
    }

    public bool AddToTeam(GameObject playerPrefab)
    {
        if (CanAddToTeam())
        {
            playerTeamPrefabs.Add(playerPrefab);
            return true;
        }
        else
        {
            Debug.LogWarning("Cannot add to team: Maximum team size reached.");
            return false;
        }

        return false;
    }


    public void RemoveFromTeam(GameObject playerPrefab)
    {
        if (playerTeamPrefabs.Contains(playerPrefab))
        {
            playerTeamPrefabs.Remove(playerPrefab);
        }
        else
        {
            Debug.LogWarning("Cannot remove from team: Player prefab not found in team.");
        }
    }
}
