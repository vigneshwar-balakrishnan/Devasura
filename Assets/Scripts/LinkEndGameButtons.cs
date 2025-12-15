using UnityEngine;
using UnityEngine.UI;

public class LinkEndGameButtons : MonoBehaviour
{
    void Start()
    {
        Button btn = GetComponent<Button>();

        if (GameFlowManager.Instance == null || btn == null)
        {
            Debug.LogError("End Game Link FAILED: Manager or Button component missing!");
            return;
        }

        // Check the button's name to determine the function to call
        if (gameObject.name == "ReplayButton") 
        {
            // Link to the function in the GameManager script
            btn.onClick.AddListener(GameManager.Instance.ReplayMatch);
            Debug.Log("ReplayButton linked successfully.");
        }
        else if (gameObject.name == "MainMenuButton")
        {
            // Link to the function in the GameFlowManager script
            btn.onClick.AddListener(GameFlowManager.Instance.GoToMainMenu);
            Debug.Log("HomeButton linked successfully.");
        }
        else
        {
            Debug.LogWarning("LinkEndGameButtons script attached to an unknown button: " + gameObject.name);
        }
        
        // Ensure you remove all Inspector On Click() events before running!
    }
}