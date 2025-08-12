using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrawLine : MonoBehaviour
{
    public List<DrawLine> allDrawLines;

    public LineRenderer lineRenderer;
    public Camera mainCamera;
    public float pointSpacing;
    public CarMove carController;
    public Transform startPoint;
    public Transform endPoint;
    public float pointThreshold;

    public GameObject playButton; // Play button shared by all lines

    private List<Vector3> points = new List<Vector3>();
    private bool isDrawing = false;
    private bool hasStartedFromStartPoint = false;
    private static bool hasPlayedAnimation = false;

    private void Awake()
    {
        allDrawLines.Add(this);
    }

    private void OnDestroy()
    {
        allDrawLines.Remove(this);
    }

    void Update()
    {
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        if (Input.GetMouseButtonDown(0))
        {
            float distanceToStart = Vector3.Distance(mouseWorldPos, startPoint.position);

            if (distanceToStart <= pointThreshold)
            {
                StartDrawing();
                AddPoint(startPoint.position);
                hasStartedFromStartPoint = true;
            }
            else
            {
                hasStartedFromStartPoint = false;
            }
        }

        if (Input.GetMouseButton(0) && isDrawing && hasStartedFromStartPoint)
        {
            AddPoint(mouseWorldPos);
        }

        if (Input.GetMouseButtonUp(0) && isDrawing && hasStartedFromStartPoint)
        {
            FinishDrawing();
        }

        CheckAllPaths();
    }

    void StartDrawing()
    {
        isDrawing = true;
        points.Clear();
        lineRenderer.positionCount = 0;
    }

    void AddPoint(Vector3 point)
    {
        if (points.Count == 0 || Vector3.Distance(points[points.Count - 1], point) > pointSpacing)
        {
            points.Add(point);
            lineRenderer.positionCount = points.Count;
            lineRenderer.SetPositions(points.ToArray());
        }
    }

    void FinishDrawing()
    {
        isDrawing = false;

        if (points.Count > 1)
        {
            float distanceToEnd = Vector3.Distance(points[points.Count - 1], endPoint.position);

            if (distanceToEnd <= pointThreshold)
            {
                points[points.Count - 1] = endPoint.position;
                lineRenderer.SetPositions(points.ToArray());
                carController.SetPath(points);
            }
            else
            {
                // Reset if end point not reached
                lineRenderer.enabled = false;
                points.Clear();
                lineRenderer.positionCount = 0;
                hasStartedFromStartPoint = false;
                lineRenderer.enabled = true;
            }
        }
    }

    public bool IsPathValid()
    {
        if (points.Count <= 1) return false;

        float distanceToStart = Vector3.Distance(points[0], startPoint.position);
        float distanceToEnd = Vector3.Distance(points[points.Count - 1], endPoint.position);

        return distanceToStart <= pointThreshold && distanceToEnd <= pointThreshold;
    }

    private void CheckAllPaths()
    {
        bool allValid = true;
        foreach (DrawLine drawLine in allDrawLines)
        {
            if (!drawLine.IsPathValid())
            {
                allValid = false;
                break;
            }
        }

        if (allValid && !hasPlayedAnimation)
        {
            playButton.SetActive(true);
            StartCoroutine(ScaleObject(playButton.transform, 1.2f, 15f));
            hasPlayedAnimation = true;
        }
        else if (!allValid)
        {
            playButton.SetActive(false);
            hasPlayedAnimation = false;
        }
    }

    public void StartCar()
    {
        foreach (DrawLine drawLine in allDrawLines)
        {
            drawLine.carController.StartMoving();
        }

        playButton.SetActive(false);
        print("=====>"+ playButton.name);
        hasPlayedAnimation = false;
    }

    IEnumerator ScaleObject(Transform target, float scaleAmount, float speed)
    {
        Vector3 originalScale = target.localScale;
        Vector3 targetScale = originalScale * scaleAmount;

        while (true)
        {
            while (Vector3.Distance(target.localScale, targetScale) > 0.01f)
            {
                target.localScale = Vector3.Lerp(target.localScale, targetScale, Time.deltaTime * speed);
                yield return null;
            }

            while (Vector3.Distance(target.localScale, originalScale) > 0.01f)
            {
                target.localScale = Vector3.Lerp(target.localScale, originalScale, Time.deltaTime * speed);
                yield return null;
            }
        }
    }
}
