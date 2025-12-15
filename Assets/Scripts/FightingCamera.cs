using UnityEngine;

public class FightingCamera : MonoBehaviour
{
    // Assign these targets in the Unity Inspector
    public Transform player1;
    public Transform player2;

    // Camera settings (Tekken style)
    public float minDistance = 5f;  // Minimum distance between players before camera pulls out
    public float maxDistance = 15f; // Maximum distance for camera pull-out (limits zoom)
    
    // Position offset relative to the center point
    // X=Side offset (should be near 0 for 2.5D), Y=Height, Z=Base distance from action
    public Vector3 baseOffset = new Vector3(0, 3.5f, -8.0f); 
    
    public float smoothSpeed = 8f; // How quickly the camera moves to the target

    void LateUpdate()
    {
        // LateUpdate ensures the camera moves *after* the characters have moved
        if (player1 == null || player2 == null)
        {
            Debug.LogWarning("FightingCamera requires both Player 1 and Player 2 transforms to be assigned!");
            return;
        }

        // 1. Find the center point between the two fighters
        Vector3 centerPoint = (player1.position + player2.position) / 2f;

        // 2. Calculate the raw distance between players
        float distance = Vector3.Distance(player1.position, player2.position);
        
        // 3. Determine the required zoom based on distance
        // We normalize the distance, then use it to adjust the Z position (pull back)
        float zoomFactor = Mathf.InverseLerp(minDistance, maxDistance, distance);
        float zAdjustment = Mathf.Lerp(0, -5f, zoomFactor); // Pull back up to 5 units maximum

        // 4. Calculate the target position
        Vector3 targetOffset = baseOffset;
        targetOffset.z += zAdjustment; // Apply the calculated zoom factor

        Vector3 targetPosition = centerPoint + targetOffset;

        // 5. Smoothly move the camera to the target position
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);

        // 6. Smoothly look at the center point (ensuring both players are always framed)
        Vector3 lookAtPoint = centerPoint + Vector3.up * 1.0f; // Look slightly above the ground
        Quaternion targetRotation = Quaternion.LookRotation(lookAtPoint - transform.position);
        
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, smoothSpeed * Time.deltaTime);
    }
}