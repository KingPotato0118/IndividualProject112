using UnityEngine;
using System.Collections.Generic;

public class terrainGenerator : MonoBehaviour
{
    private EdgeCollider2D edgeCollider;
    private LineRenderer lineRenderer;

    private int hillCount = 20;
    private int resolution = 50;

    private float minWidth = 8f;
    private float maxWidge = 15f;
    
    private float minHeight = 3f;
    private float maxHeight = 6f;
    
    private List<Vector2> terrainPoints = new List<Vector2>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        edgeCollider = GetComponent<EdgeCollider2D>();
        lineRenderer = GetComponent<LineRenderer>();

        GenerateTerrain();
    }

    void GenerateTerrain()
    {
        float currentX = 0f;
        float currentY = 0f;
        
        terrainPoints.Clear();
        terrainPoints.Add(new Vector2(currentX, currentY));

        for (int i = 0; i < hillCount; i++)
        {
            float width = Random.Range(minWidth, maxWidge);
            float height = Random.Range(minHeight, maxHeight);

            float targetY;

            // Alternate uphill and downhill
            if (i % 2 == 0)
            {
                targetY = -height;
            }
            else
            {
                targetY = height;
            }

            for (int j = 0; j < resolution; j++)
            {
                float t = (float)j / resolution;
                float x = currentX + t * width;

                float smoothT = (1f - Mathf.Cos(t * Mathf.PI)) / 2f;
                float y = Mathf.Lerp(currentY, targetY, smoothT);

                terrainPoints.Add(new Vector2(x, y));
            }
            currentX += width;
            currentY = targetY;
        }
        UpdateTerrain();
    }

    void UpdateTerrain()
    {
        edgeCollider.points = terrainPoints.ToArray();

        lineRenderer.positionCount = terrainPoints.Count;
        lineRenderer.useWorldSpace = false;

        for (int i = 0; i < terrainPoints.Count; i++)
        {
            lineRenderer.SetPosition(i, terrainPoints[i]);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
