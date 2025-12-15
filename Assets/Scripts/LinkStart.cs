using UnityEngine;
using UnityEngine.UI;

public class LinkStartGameButton : MonoBehaviour
{
    void Start()
    {
        // 1. Get the Button component attached to this GameObject.
        Button btn = GetComponent<Button>();

        // 2. Check for the persistent GameFlowManager instance and the Button component itself.
        if (GameFlowManager.Instance != null && btn != null)
        {
            // 3. Link the button click event directly to the persistent manager's function.
            // This is the functional equivalent of setting the OnClick() event in the Inspector.
            btn.onClick.AddListener(GameFlowManager.Instance.StartMatch);
            Debug.Log("Start Game button successfully linked to persistent StartMatch.");
        }
        else
        {
            // Log an error if the linking fails, helping with debugging.
            Debug.LogError("Start Button Link FAILED: GameFlowManager instance or Button component is missing!");
        }
    }
}