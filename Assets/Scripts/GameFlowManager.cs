using UnityEngine;
using UnityEngine.SceneManagement;

// This must be placed on a persistent GameObject (like the GameManager)
public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance;

    // --- 1. Character Selection Storage (Use strings for Prefab Names) ---
    public string selectedPlayerPrefabName = "Ravana_Prefab";
    public string selectedOpponentPrefabName = "Asura_Prefab";

    // --- 2. Scene Names ---
    private const string MAIN_MENU_SCENE = "MainMenu";
    private const string CHAR_SELECT_SCENE = "CharacterSelect";
    private const string FIGHT_SCENE = "FightScene";

    void Awake()
    {
        // 1. Check if an instance already exists
        if (Instance == null)
        {
            // 2. If no instance exists, this is the one.
            Instance = this;
            
            // Make this script persistent across scenes
            DontDestroyOnLoad(gameObject); 
            Debug.Log("GameFlowManager created and set as persistent.");
        }
        else
        {
            // 3. If an instance already exists (the persistent one), destroy this new one.
            Debug.LogWarning("Duplicate GameFlowManager detected. Destroying the new one.");
            Destroy(gameObject);
        }
    }

    // --- 3. Scene Navigation Methods ---
    public void StartMatch()
    {
        // No need for logs here, let's keep it clean
        SceneManager.LoadScene(FIGHT_SCENE);
    }

    public void GoToCharacterSelect()
    {
        SceneManager.LoadScene(CHAR_SELECT_SCENE);
    }

    public void GoToMainMenu()
    {
        // Ensure Time is normalized when returning to menu
        Time.timeScale = 1f; 
        SceneManager.LoadScene(MAIN_MENU_SCENE);
    }

    // --- 4. Selection Methods ---
    public void SetPlayer(string prefabName)
    {
        selectedPlayerPrefabName = prefabName;
        Debug.Log("Player selected: " + prefabName);
    }

    public void SetOpponent(string prefabName)
    {
        selectedOpponentPrefabName = prefabName;
        Debug.Log("Opponent selected: " + prefabName);
    }
}