using UnityEngine;
using System.Collections.Generic;

public class TerrainGenerator : MonoBehaviour
{
    private EdgeCollider2D edgeCollider;
    private LineRenderer lineRenderer;

    [SerializeField] private Transform player;

    [SerializeField] private int resolution = 50;

    [SerializeField] private float minWidth = 8f;
    [SerializeField] private float maxWidth = 15f;

    [SerializeField] private float minHeight = 3f;
    [SerializeField] private float maxHeight = 6f;

    [SerializeField] private float generateDistance = 120f;
    [SerializeField] private float removeDistance = 30f;
    
    [SerializeField] private float startingHeight = 25f;
    [SerializeField] private float startingWidth = 30f;

    private float currentX = 0f;
    private float currentY = 0f;

    private int hillCount = 0;

    private List<Vector2> terrainPoints = new List<Vector2>();

    void Start()
    {
        edgeCollider = GetComponent<EdgeCollider2D>();
        lineRenderer = GetComponent<LineRenderer>();

        currentY = startingHeight;
        
        terrainPoints.Add(new Vector2(currentX, currentY));

        GenerateTerrain();
        UpdateTerrain();
    }

    void Update()
    {
        bool terrainChanged = false;

        // Generate more terrain if the player is getting close
        if (currentX < player.position.x + generateDistance)
        {
            GenerateTerrain();
            terrainChanged = true;
        }

        // Remove terrain far behind the player
        while (terrainPoints.Count > 2 && terrainPoints[1].x < player.position.x - removeDistance)
        {
            terrainPoints.RemoveAt(0);
            terrainChanged = true;
        }

        // Only update the terrain if something changed
        if (terrainChanged)
        {
            UpdateTerrain();
        }
    }

    void GenerateTerrain()
    {
        while (currentX < player.position.x + generateDistance)
        {
            GenerateHill();
        }
    }

    void GenerateHill()
    {
        float width = Random.Range(minWidth, maxWidth);
        float height = Random.Range(minHeight, maxHeight);

        float targetY;

        if (hillCount == 0)
        {
            width = startingWidth;
            targetY = -height;
        }
        // Alternate between downhill and uphill
        if (hillCount % 2 == 0)
        {
            targetY = -height;
        }
        else
        {
            targetY = height;
        }

        // Generate the points along the slope
        for (int j = 1; j <= resolution; j++)
        {
            float t = (float)j / resolution;

            float x = currentX + t * width;

            float smoothT = (1f - Mathf.Cos(t * Mathf.PI)) / 2f;

            float y = Mathf.Lerp(currentY, targetY, smoothT);

            terrainPoints.Add(new Vector2(x, y));
        }

        currentX += width;
        currentY = targetY;

        hillCount++;
    }
    
    //draws the hills
    void UpdateTerrain()
    {
        edgeCollider.points = terrainPoints.ToArray();

        lineRenderer.positionCount = terrainPoints.Count;
        lineRenderer.useWorldSpace = false;

        float offset = lineRenderer.startWidth / 2f;
        
        for (int i = 0; i < terrainPoints.Count; i++)
        {
            lineRenderer.SetPosition(i, terrainPoints[i] + Vector2.down * offset);
        }
    }
}