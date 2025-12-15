using UnityEngine;
using UnityEngine.UI;

public class LinkSelectionButton : MonoBehaviour
{
    // Set this in the Inspector for each button (e.g., "Ravana" or "Indra")
    public string characterName = ""; 
    
    // Check this box in the Inspector for Player selection buttons
    public bool isPlayerSelection = true; 

    void Start()
    {
        Button btn = GetComponent<Button>();

        if (GameFlowManager.Instance != null && !string.IsNullOrEmpty(characterName))
        {
            if (isPlayerSelection)
            {
                // Link to the SetPlayer function
                btn.onClick.AddListener(() => GameFlowManager.Instance.SetPlayer(characterName));
            }
            else
            {
                // Link to the SetOpponent function
                btn.onClick.AddListener(() => GameFlowManager.Instance.SetOpponent(characterName));
            }
        }
        else
        {
            Debug.LogError("Button Link Error: GameFlowManager instance missing or characterName not set for " + gameObject.name);
        }
    }
}