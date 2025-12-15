using UnityEngine;
using TMPro; // Needed for TextMeshProUGUI

public class LinkEndGameCanvas : MonoBehaviour
{
    void Start()
    {
        // 1. Check for the persistent manager
        if (GameManager.Instance != null)
        {
            // 2. Assign this Canvas GameObject to the static field in GameManager
            GameManager.EndMatchCanvas = gameObject;
            
            // 3. Find the WinnerText component inside this Canvas and assign it
            GameManager.WinnerText = GetComponentInChildren<TextMeshProUGUI>();

            // 4. Ensure the Canvas is hidden on load (This is the critical step!)
            gameObject.SetActive(false); 

            Debug.Log("EndGameCanvas self-linked to persistent GameManager.");
        }
    }
}