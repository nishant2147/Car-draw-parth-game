using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarMove : MonoBehaviour
{
    public float speed;
    private List<Vector3> pathPoints = new List<Vector3>();
    private List<Vector3> linePoints = new List<Vector3>();
    private int targetIndex = 0;
    private bool isMoving = false;
    public int parkdirection;
    public GameObject BlastEffectPrefab;

    public DrawLine pathDrawer;
    private bool hasStartedErasing = false;

    public LevelManager levelManager;

    void Update()
    {
        if (isMoving && pathPoints.Count > 0)
        {
            Vector3 targetPosition = pathPoints[targetIndex];
            float distanceToTarget = Vector3.Distance(transform.position, targetPosition);

            // Slow down when near the last point
            /*float currentSpeed = speed;
            if (targetIndex == pathPoints.Count - 1 && distanceToTarget < 1.5f)
            {
                currentSpeed = Mathf.Lerp(speed, 0.5f, 1 - (distanceToTarget / 1.5f));
            }*/

            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

            // Optional: Rotate the car towards direction
            Vector3 direction = targetPosition - transform.position;
            if (direction != Vector3.zero)
            {
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, 0, angle + 90f);
            }

            if (!hasStartedErasing && Vector3.Distance(transform.position, pathPoints[0]) < 0.5f)
            {
                hasStartedErasing = true;
                //pathDrawer.HideLineRenderer();
            }

            if (Vector3.Distance(transform.position, targetPosition) < 0.5f)
            {
                targetIndex++;
                if (targetIndex >= pathPoints.Count)
                {
                    isMoving = false;
                    StartCoroutine(ParkPerfectly());
                    //OnMovementComplete();
                    // Reached end of path, you can trigger win here!
                }
            }
        }
    }
    private IEnumerator ParkPerfectly()
    {
        Vector3 targetPos = pathDrawer.endPoint.position;
        Quaternion targetRot = Quaternion.Euler(0, 0, parkdirection);

        float time = 0f;
        float duration = 0.5f;

        Vector3 startPos = transform.position;
        Quaternion startRot = transform.rotation;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            transform.position = Vector3.Lerp(startPos, targetPos, t);
            transform.rotation = Quaternion.Lerp(startRot, targetRot, t);

            yield return null;
        }

        transform.position = targetPos;
        transform.rotation = targetRot;

        //pathDrawer.HideLineRenderer();

        Debug.Log("Perfect parking complete!");

        if (levelManager != null)
        {
            levelManager.ShowNextLevel();
        }
    }

    /*private void EraseLineBehindCar()
    {
        float eraseDistance = 0.5f;
        Vector3 carPosition = transform.position;
        bool pointsRemoved = false;

        for (int i = linePoints.Count - 1; i >= 0; i--)
        {
            float distance = Vector3.Distance(linePoints[i], carPosition);
            if (distance < eraseDistance)
            {
                linePoints.RemoveAt(i);
                pointsRemoved = true;
            }
        }

        if (pointsRemoved)
        {
            pathDrawer.UpdateLineRenderer(linePoints);
        }

        if (linePoints.Count == 0)
        {
            pathDrawer.HideLineRenderer();
        }
    }*/

    /*private void OnMovementComplete()
    {
        pathDrawer.HideLineRenderer();
    }*/
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Wall"))
        {
            SpawnEffect();
            Destroy(gameObject);
        }

        if (collision.collider.CompareTag("Car"))
        {
            SpawnEffect();
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
    private void SpawnEffect()
    {
        if (BlastEffectPrefab != null)
        {
            Instantiate(BlastEffectPrefab, transform.position, Quaternion.identity);
        }
    }

    public void SetPath(List<Vector3> points)
    {
        pathPoints = new List<Vector3>(points);
        linePoints = new List<Vector3>(points);
        targetIndex = 0;
        hasStartedErasing = false;
    }

    public void StartMoving()
    {
        if (pathPoints.Count > 0)
        {
            isMoving = true;     
        }
    }
}
