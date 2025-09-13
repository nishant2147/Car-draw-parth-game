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

    public LevelManager levelManager;

    void Update()
    {
        if (isMoving && pathPoints.Count > 0)
        {
            Vector3 targetPosition = pathPoints[targetIndex];
            float distanceToTarget = Vector3.Distance(transform.position, targetPosition);

            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

            Vector3 direction = targetPosition - transform.position;
            if (direction != Vector3.zero)
            {
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, 0, angle + 90f);
            }

            if (Vector3.Distance(transform.position, targetPosition) < 0.5f)
            {
                EraseLineUpTo(targetIndex);
                targetIndex++;
                if (targetIndex >= pathPoints.Count)
                {
                    isMoving = false;
                    StartCoroutine(ParkPerfectly());
                }
            }
        }
    }
    private void EraseLineUpTo(int index)
    {
        if (pathDrawer != null && pathDrawer.lineRenderer != null)
        {
            int remainingPoints = pathPoints.Count - index;

            if (remainingPoints > 0)
            {
                Vector3[] newPositions = new Vector3[remainingPoints];
                pathPoints.CopyTo(index, newPositions, 0, remainingPoints);

                pathDrawer.lineRenderer.positionCount = remainingPoints;
                pathDrawer.lineRenderer.SetPositions(newPositions);
            }
            else
            {
                pathDrawer.lineRenderer.positionCount = 0;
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

        Debug.Log("Perfect parking complete!");

        if (levelManager != null)
        {
            levelManager.CarParked(this);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Wall"))
        {
            SpawnEffect();
            Destroy(gameObject);
            Debug.Log("Game Over===!");
        }

        if (collision.collider.CompareTag("Car"))
        {
            SpawnEffect();
            Destroy(collision.gameObject);
            Destroy(gameObject);
            Debug.Log("Game Over===!");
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
    }

    public void StartMoving()
    {
        if (pathPoints.Count > 0)
        {
            isMoving = true;     
        }
    }
}
