using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class RotationManager : MonoBehaviour
{
    public float rotationDuration = 0.25f; // forgás hossza animációban

    public bool isRotating = false;

    private bool IsRotating() => isRotating;

    public GridManager gridManager;

    public void RotateSlices(List<CircleSlice> slices, Vector3 pivot, bool clockwise)
    {
        if (!isRotating)
        {
            StartCoroutine(RotateCoroutine(slices, pivot, clockwise));
        }
    }

    private IEnumerator RotateCoroutine(List<CircleSlice> slices, Vector3 pivot, bool clockwise)
    {
        isRotating = true;

        float elapsed = 0f;
        float angle = clockwise ? -90f : 90f;

        // Eredeti pozíciók és rotációk
        Dictionary<CircleSlice, Vector3> startPositions = new Dictionary<CircleSlice, Vector3>();
        Dictionary<CircleSlice, Quaternion> startRotations = new Dictionary<CircleSlice, Quaternion>();

        foreach (var slice in slices)
        {
            startPositions[slice] = slice.transform.position;
            startRotations[slice] = slice.transform.rotation;
        }

        while (elapsed < rotationDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / rotationDuration);
            float currentAngle = Mathf.Lerp(0, angle, t);

            foreach (var slice in slices)
            {
                Vector3 dir = startPositions[slice] - pivot;
                Quaternion rot = Quaternion.Euler(0, 0, currentAngle);
                Vector3 newPos = pivot + rot * dir;

                slice.transform.position = newPos;
                slice.transform.rotation = startRotations[slice] * Quaternion.Euler(0, 0, currentAngle);
            }

            yield return null;
        }

        // Végleges 90°-os pozícióba állítás
        foreach (var slice in slices)
        {
            Vector3 dir = startPositions[slice] - pivot;
            Quaternion rot = Quaternion.Euler(0, 0, angle);
            Vector3 finalPos = pivot + rot * dir;

            slice.transform.position = finalPos;
            slice.transform.rotation = startRotations[slice] * Quaternion.Euler(0, 0, angle);
            slice.Rotate90(clockwise); // logikai forgás

        }

        UpdateGridPositions(slices);

        //todo ellenõrizni, hogy jó helyen vagyunk-e
        gridManager.CheckColors();

    }

    void UpdateGridPositions(List<CircleSlice> slices)
    {
        Dictionary<Vector2Int, CircleSlice> tempMap = new Dictionary<Vector2Int, CircleSlice>();

        foreach (var slice in slices)
        {
            Vector2Int newGridPos = Vector2Int.RoundToInt(new Vector2(slice.transform.position.x, slice.transform.position.y));
            tempMap[newGridPos] = slice;
        }

        foreach (var kvp in tempMap)
        {
            int x = kvp.Key.x;
            int y = kvp.Key.y;

            // Biztonsági ellenõrzés
            if (y >= 0 && y < gridManager.gridRows.Count &&
                x >= 0 && x < gridManager.gridRows[y].row.Count)
            {
                gridManager.gridRows[y].row[x] = kvp.Value.gameObject;

                kvp.Value.gridX = x;
                kvp.Value.gridY = y;
            }
            else
            {
                Debug.LogWarning($"Pozíción kívüli frissítés próbálkozás: ({x}, {y})");
            }
        }
    }

}