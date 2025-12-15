using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    // Singleton pattern to access the manager easily from any script
    public static GameManager Instance { get; private set; }
    
    // === UI References (For End Match Screen) ===
    [Header("End Game UI References (Static - Set by Canvas Script)")]
    // **CRITICAL CHANGE**: Use public static so LinkEndGameCanvas.cs can access and set them.
    public static GameObject EndMatchCanvas; 
    public static TextMeshProUGUI WinnerText; 

    private void Awake()
    {
        // Enforce Singleton: only one GameManager can exist
        if (Instance == null)
        {
            Instance = this;
            // The GameFlowManager handles the main DontDestroyOnLoad
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // public void EndMatch(string winnerName)
    // {
    //     Debug.Log("MATCH OVER! Winner is: " + winnerName);
        
    //     // Ensure no subsequent damage or actions can occur
    //     Time.timeScale = 0f; // PAUSE all game physics and updates
        
    //     // 1. Show the End Match UI
    //     // **CRITICAL CHANGE**: Use the new static field we defined
    //     if (EndMatchCanvas != null) 
    //     {
    //         EndMatchCanvas.SetActive(true);
            
    //         // **CRITICAL CHANGE**: Use the new static field we defined
    //         if (WinnerText != null) 
    //         {
    //             // Set the winner message
    //             WinnerText.text = winnerName + " WINS!"; 
    //         }
    //     }
    // }
public void EndMatch(string winnerName)
    {
        // ... (other logic)
        
        // Ensure no subsequent damage or actions can occur
        Time.timeScale = 0f; 
        
        // 1. Show the End Match UI
        if (GameManager.EndMatchCanvas != null) 
        {
            Debug.Log("SUCCESS: EndMatchCanvas reference found. Attempting to activate."); // <--- ADD THIS LINE
            GameManager.EndMatchCanvas.SetActive(true);
            
            if (GameManager.WinnerText != null) 
            {
                GameManager.WinnerText.text = winnerName + " WINS!"; 
            }
        }
        else // <--- ADD THIS 'ELSE' BLOCK
        {
            Debug.LogError("FATAL ERROR: EndMatchCanvas is NULL. The LinkEndGameCanvas script failed to run.");
        }
    }
    // =======================================================
    // NEW FUNCTIONALITY: CALLED BY REPLAY BUTTON
    // =======================================================

    public void ReplayMatch()
    {
        // 1. Unpause the game
        Time.timeScale = 1f; 
        
        // 2. Reload the current scene (FightScene)
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    // NOTE: The Home button should call GameFlowManager.Instance.GoToMainMenu()
}