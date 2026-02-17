using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightingCamera1 : MonoBehaviour
{
    [Header("Targets")]
    public Transform player1;
    public Transform player2;

    [Header("Settings")]
    public float minZoom = 5f;        // Closest the camera can get
    public float maxZoom = 12f;       // Furthest the camera can get
    public float zoomFactor = 1.5f;   // Lower number = Zooms out faster
    public float smoothTime = 0.1f;   // Lower number = Snappier camera (standard for fighting games)
    public float zoomSpeed = 5f;      
    
    [Header("Height & Position")]
    public float yOffset = 1.5f;      // How high off the ground the camera sits
    
    [Header("Boundaries (Set wide to test)")]
    public float minX = -20f;         // Far left wall
    public float maxX = 20f;          // Far right wall

    private Camera cam;
    private Vector3 currentVelocity;

    void Start()
    {
        cam = GetComponent<Camera>();
        
        // Safety check to prevent errors if you forget to assign players
        if (player1 == null || player2 == null)
        {
            Debug.LogError("Assign Player 1 and Player 2 in the Inspector!");
            enabled = false; 
        }
    }

    void LateUpdate()
    {
        if (player1 == null || player2 == null) return;

        MoveCamera();
        ZoomCamera();
    }

    void MoveCamera()
    {
        // 1. Calculate the exact midpoint between the two players
        //Vector3 centerPoint = (player1.position + player2.position) / 2f;
        Vector3 centerPoint = (player1.position + player2.position) / 2f;

        // 2. Clamp the X position so we don't go past the level edges
        // We account for the camera's width so the edge of the screen stops at the wall
        float camHeight = cam.orthographicSize;
        float camWidth = camHeight * cam.aspect;
        
        float clampedX = Mathf.Clamp(centerPoint.x, minX + camWidth, maxX - camWidth);

        // 3. Create the target position
        // We use 'yOffset' to keep the camera at a steady height (good for Street Fighter style)
        Vector3 targetPosition = new Vector3(clampedX, yOffset, -10f);

        // 4. Smoothly move there
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, smoothTime);
    }

    void ZoomCamera()
    {
        // 1. Get distance between players
        float distance = Vector3.Distance(player1.position, player2.position);

        // 2. Determine how big the camera should be
        float targetSize = minZoom + (distance / zoomFactor);
        
        // 3. Clamp it (Don't let it zoom in too close or too far out)
        targetSize = Mathf.Clamp(targetSize, minZoom, maxZoom);

        // 4. Smoothly apply the zoom
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetSize, Time.deltaTime * zoomSpeed);
    }

    // VISUAL DEBUGGING: This draws lines in the Scene view so you can see the logic
    void OnDrawGizmos()
    {
        if (player1 == null || player2 == null) return;

        // Draw a line connecting the players
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(player1.position, player2.position);

        // Draw a Green Sphere at the calculated Center Point
        Vector3 center = (player1.position + player2.position) / 2f;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(center, 0.5f);
        
        // Draw the Boundaries
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(minX, -10, 0), new Vector3(minX, 10, 0)); // Left Wall
        Gizmos.DrawLine(new Vector3(maxX, -10, 0), new Vector3(maxX, 10, 0)); // Right Wall
    }
}