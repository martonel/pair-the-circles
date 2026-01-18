using System.Collections.Generic;
using UnityEngine;

public class MouseSelector : MonoBehaviour
{
    public GridManager gridManager;
    public RotationManager rotationManager;

    public Vector2Int selectedCenter;
    public List<CircleSlice> selected = new List<CircleSlice>();

    public Rotation rotation;

    public int startPoints = 100;

    public bool isClickable = true;

    void Update()
    {
        if (rotationManager.isRotating) return;

        Vector3 worldMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2Int gridPos = new Vector2Int(Mathf.FloorToInt(worldMouse.x), Mathf.FloorToInt(worldMouse.y));

        selectedCenter = gridPos; // ezt frissíthetjük is, ha UI-t akarsz rajzolni hozzá

        if (Input.GetMouseButtonDown(0) && isClickable)
        {
            TryRotate(gridPos, !rotation.isRight); // bal gomb
        }
        //else if (Input.GetMouseButtonDown(1))
        //    TryRotate(gridPos, true);  // jobb gomb
    }

    public void RandomClick(Vector2Int randomPos)
    {
        TryRotate(randomPos, !rotation.isRight); // bal gomb
    }

    void TryRotate(Vector2Int centerPos, bool clockwise)
    {
        selected = GetSelectedSlices(centerPos);

        if (selected.Count == 4)
        {
            Vector3 pivot = GetCenterPoint(selected);
            rotationManager.RotateSlices(selected, pivot, clockwise);
            gridManager.subCoinNumber();
        }
    }

    List<CircleSlice> GetSelectedSlices(Vector2Int basePos)
    {
        List<CircleSlice> selectedSlices = new List<CircleSlice>();

        for (int dx = 0; dx <= 1; dx++)
        {
            for (int dy = 0; dy <= 1; dy++)
            {
                int x = basePos.x + dx;
                int y = basePos.y + dy;

                GameObject obj = gridManager.GetSlice(x, y);
                if (obj != null)
                {
                    CircleSlice slice = obj.GetComponent<CircleSlice>();
                    if (slice != null)
                    {
                        selectedSlices.Add(slice);
                        if(slice.gameObject.tag == "blockingCircle")
                        {
                            return new List<CircleSlice>();
                        }
                        //Debug.Log("AddSlice: " + slice.name);
                    }
                    else
                    {
                        Debug.Log("slice is null!");
                    }
                }
            }
        }

        return selectedSlices;
    }

    Vector3 GetCenterPoint(List<CircleSlice> slices)
    {
        Vector3 sum = Vector3.zero;
        foreach (var s in slices) sum += s.transform.position;
        return sum / slices.Count;
    }
}