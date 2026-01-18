using System.Collections.Generic;
using UnityEngine;

public class CircleSlice : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Color[] possibleColors;

    private int rotation; // 0, 90, 180, 270
    private Color currentColor;

    public int gridX;
    public int gridY;

    public void InitSafeColor(List<GridRow> gridRows)
    {
        rotation = 90 * Random.Range(0, 4);
        transform.rotation = Quaternion.Euler(0, 0, rotation);
        Color selectedColor;

        do
        {
            selectedColor = possibleColors[Random.Range(0, possibleColors.Length)];
        }
        while (WouldCauseMatch(selectedColor, gridRows));

        SetColor(selectedColor);
    }
    private bool WouldCauseMatch(Color color, List<GridRow> gridRows)
    {
        // Méretellenõrzés
        if (gridRows.Count <= gridY || gridRows[gridY].row.Count <= gridX)
            return false;

        // Segédfüggvény: lekér egy színt biztonságosan
        Color? GetColorAt(int x, int y)
        {
            if (x < 0 || y < 0 || y >= gridRows.Count || x >= gridRows[y].row.Count)
                return null;

            GameObject obj = gridRows[y].row[x];
            if (obj == null) return null;

            return obj.transform.GetChild(0).GetComponent<SpriteRenderer>().color;
        }

        // Vízszintesen: x-1, x-2, x-3
        if (gridX >= 3)
        {
            var c1 = GetColorAt(gridX - 1, gridY);
            var c2 = GetColorAt(gridX - 2, gridY);
            var c3 = GetColorAt(gridX - 3, gridY);
            if (c1 == color && c2 == color && c3 == color) return true;
        }

        // Függõlegesen: y-1, y-2, y-3
        if (gridY >= 3)
        {
            var c1 = GetColorAt(gridX, gridY - 1);
            var c2 = GetColorAt(gridX, gridY - 2);
            var c3 = GetColorAt(gridX, gridY - 3);
            if (c1 == color && c2 == color && c3 == color) return true;
        }

        // Átló bal-fel: x-1,y-1 -> x-2,y-2 -> x-3,y-3
        if (gridX >= 3 && gridY >= 3)
        {
            var c1 = GetColorAt(gridX - 1, gridY - 1);
            var c2 = GetColorAt(gridX - 2, gridY - 2);
            var c3 = GetColorAt(gridX - 3, gridY - 3);
            if (c1 == color && c2 == color && c3 == color) return true;
        }

        // Átló jobb-fel: x+1,y-1 -> x+2,y-2 -> x+3,y-3
        if (gridX <= gridRows[gridY].row.Count - 4 && gridY >= 3)
        {
            var c1 = GetColorAt(gridX + 1, gridY - 1);
            var c2 = GetColorAt(gridX + 2, gridY - 2);
            var c3 = GetColorAt(gridX + 3, gridY - 3);
            if (c1 == color && c2 == color && c3 == color) return true;
        }

        return false;
    }

    public void Rotate90(bool clockwise)
    {
        rotation += clockwise ? -90 : 90;
        rotation = (rotation + 360) % 360;
        transform.rotation = Quaternion.Euler(0, 0, rotation);
    }


    public void SetColor(Color color)
    {
        spriteRenderer.color = color;
    }

    public Color GetColor() => currentColor;
    public int GetRotation() => rotation;
}