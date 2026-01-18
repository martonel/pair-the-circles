using System.Collections;
using UnityEngine;

public class RandomGridClicker : MonoBehaviour
{
    public GridManager gridManager;
    public MouseSelector mouseSelector;
    public float interval = 10f; // 10 másodperc

    private int gridWidth;
    private int gridHeight;

    void Start()
    {
        // A méretek lekérése a gridManager-bõl
        gridHeight = gridManager.gridRows.Count;
        gridWidth = gridManager.gridRows[0].row.Count;

        StartCoroutine(AutoClickRoutine());
    }

    IEnumerator AutoClickRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(interval);
            ClickRandomTile();
        }
    }

    void ClickRandomTile()
    {
        int x = Random.Range(0, gridWidth);
        int y = Random.Range(0, gridHeight);

        GameObject tile = gridManager.gridRows[y].row[x];

        if (tile != null)
        {
            // Kattintás szimulálása
            Vector2Int vector2Int = new Vector2Int(x, y);
            mouseSelector.RandomClick(vector2Int);

            //Debug.Log($"Random click at ({x}, {y})");
        }
    }
}
