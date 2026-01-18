using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;



[System.Serializable]
public class GridRow
{
    public List<GameObject> row = new List<GameObject>();
}
public class GridManager : MonoBehaviour
{
    public GameObject circleSlicePrefab;

    //új rész
    public GameObject circlePrefab;
    public int numberOfCircleprefab = 3;


    public int gridWidth = 6;
    public int gridHeight = 6;
    public float cellSize = 1f;

    public int coinNumber = 50;

    public TMP_Text coinText = null;

    public List<GridRow> gridRows = new List<GridRow>();

    public float fallSpeed = 4f; // animáció sebessége

    public Animator anim;

    public Animator endAnim;

    public RotationManager rotationManager;

    private int activeMoveAnimations = 0;

    public bool isClickable = true;

    private int perfectCircleNumber = 0;

    public static object Instance { get; internal set; }


    public AudioSource simpleAudio;
    public AudioSource perfectAudio;
    public AudioSource strikeAudio;
    void Start()
    {
        SetCoinText(coinNumber.ToString());
        gridRows.Clear(); // biztos, ami biztos, tisztítjuk a régit

        for (int y = 0; y < gridHeight; y++)
        {
            GridRow newRow = new GridRow();

            for (int x = 0; x < gridWidth; x++)
            {
                Vector2 pos = new Vector2(x * cellSize, y * cellSize);
                GameObject slice = Instantiate(circleSlicePrefab, pos, Quaternion.identity, transform);
                slice.name = slice.name + y + x;

                CircleSlice circleSlice = slice.GetComponent<CircleSlice>();
                circleSlice.gridX = x;
                circleSlice.gridY = y;
                circleSlice.InitSafeColor(gridRows);

                newRow.row.Add(slice);
            }

            gridRows.Add(newRow);
        }
        SceneScheckStart();
    }


    public void SceneScheckStart()
    {
        string name = SceneManager.GetActiveScene().name;
        if (name.Equals("Level2") || name.Equals("Level4"))
        {
            PlaceRandomCircles(3);
        }
    }

    private void SetCoinText(string text)
    {
        if(coinText != null)
        {
            coinText.text = text;
        }
    }


    void PlaceRandomCircles(int count)
    {
        HashSet<Vector2Int> usedPositions = new HashSet<Vector2Int>();
        int placed = 0;

        List<int> allowedRows = new List<int>();
        for (int y = 0; y < gridHeight; y++)
        {
            if (y % 2 == 0 && y != 0) // csak a 2, 4, 6 indexû sorokat engedjük (3., 5., 7.)
            {
                allowedRows.Add(y);
            }
        }

        while (placed < count)
        {
            int x = Random.Range(0, gridWidth);
            int y = allowedRows[Random.Range(0, allowedRows.Count)];
            Vector2Int pos = new Vector2Int(x, y);

            if (!usedPositions.Contains(pos))
            {
                usedPositions.Add(pos);

                // régi slice törlése
                GameObject oldSlice = gridRows[y].row[x];
                Destroy(oldSlice);

                // új példány létrehozása
                Vector2 worldPos = new Vector2(x * cellSize, y * cellSize);
                GameObject circle = Instantiate(circlePrefab, worldPos, Quaternion.identity, transform);
                circle.name = "PerfectCircle";

                CircleSlice circleSlice = circle.GetComponent<CircleSlice>();
                circleSlice.gridX = x;
                circleSlice.gridY = y;
                circleSlice.InitSafeColor(gridRows);

                // frissítés a grid-ben
                gridRows[y].row[x] = circle;

                placed++;
            }
        }
    }
    public GameObject GetSlice(int x, int y)
    {
        if (y < gridRows.Count && x < gridRows[0].row.Count)
        {
            try
            {
                return gridRows[y].row[x];
            }
            catch
            {
                return null;
            }
        }
        return null;
    }



    public void CheckColors()
    {
        List<Vector2Int> toRemove = new List<Vector2Int>();

        for (int i = 0; i < gridHeight - 1; i++)
        {
            for (int j = 0; j < gridWidth - 1; j++)
            {
                GameObject a = gridRows[i].row[j];
                GameObject b = gridRows[i].row[j + 1];
                GameObject c = gridRows[i + 1].row[j];
                GameObject d = gridRows[i + 1].row[j + 1];

                if (a == null || b == null || c == null || d == null) continue;

                

                Color color = a.transform.GetChild(0).GetComponent<SpriteRenderer>().color;

                if (b.transform.GetChild(0).GetComponent<SpriteRenderer>().color == color &&
                    c.transform.GetChild(0).GetComponent<SpriteRenderer>().color == color &&
                    d.transform.GetChild(0).GetComponent<SpriteRenderer>().color == color)
                {
                    //színek megfelelõek

                    Debug.Log(a.name + " " + b.name + " " + c.name + " " + d.name);
                    if(a.name.Equals("PerfectCircle") || 
                        b.name.Equals("PerfectCircle") || 
                        c.name.Equals("PerfectCircle") || 
                        d.name.Equals("PerfectCircle"))
                    {
                        Debug.Log("remove");
                        RemoveAllOfColor(color);
                        if (strikeAudio != null)
                        {
                            strikeAudio.Play();
                        }
                        //Debug.Log("STRIKE MATCH!!");
                        if (anim != null)
                        {
                            anim.Play("removeMatchAnim");
                        }
                        coinNumber += 50;


                    }
                    else if (a.transform.eulerAngles.z == 90
                        && b.transform.eulerAngles.z == 180
                        && c.transform.eulerAngles.z == 0
                        && d.transform.eulerAngles.z == 270)
                    {
                        perfectCircleNumber++;
                        if (perfectAudio != null)
                        {
                            perfectAudio.Play();
                        }
                        //Debug.Log("PERFECT MATCH!!");
                        if (anim != null)
                        {
                            anim.Play("perfectMatchAnim");
                        }
                        coinNumber += 100;
                    }
                    else
                    {
                        if (simpleAudio != null)
                        {
                            simpleAudio.Play();
                        }
                        if (anim != null)
                        {
                            anim.Play("matchAnim");
                        }
                        coinNumber += 10;
                    }
                    SetCoinText(coinNumber.ToString());
                    

                    toRemove.Add(new Vector2Int(j, i));
                    toRemove.Add(new Vector2Int(j + 1, i));
                    toRemove.Add(new Vector2Int(j, i + 1));
                    toRemove.Add(new Vector2Int(j + 1, i + 1));
                }
            }
        }
        //Debug.Log("eljut");

        if (toRemove.Count > 0)
        {
            StartCoroutine(RemoveAndFall(toRemove));
            //Debug.Log("rotating false1");
        }
        else
        {
            rotationManager.isRotating = false;
            //Debug.Log("rotating false2");
        }

        if(coinNumber == 0 && isClickable)
        {
            endAnim.Play("EndAnim");
        }
        if (isClickable)
        {
            SceneScheck();
        }
    }

    public void SceneScheck()
    {
        string name = SceneManager.GetActiveScene().name;
        if (name.Equals("Level1"))
        {
            if(coinNumber >= 100)
            {
                endAnim.Play("LevelWinAnimUp");
            }
        }else if (name.Equals("Level2"))
        {
            GameObject[] orbs = GameObject.FindGameObjectsWithTag("blockingCircle");
            if(orbs.Length == 0)
            {
                endAnim.Play("LevelWinAnimUp");
            }
        }
        else if (name.Equals("Level3"))
        {
            if(perfectCircleNumber != 0)
            {
                endAnim.Play("LevelWinAnimUp");
            }
        }
        else if (name.Equals("Level4"))
        {
            if (coinNumber >= 300)
            {
                endAnim.Play("LastWinAnimUp");
            }
        }
    }

    public void RemoveAllOfColor(Color targetColor)
    {
        List<Vector2Int> positionsToRemove = new List<Vector2Int>();

        for (int y = 0; y < gridHeight; y++)
        {
            for (int x = 0; x < gridWidth; x++)
            {
                GameObject obj = gridRows[y].row[x];
                if (obj == null) continue;

                SpriteRenderer sr = obj.transform.GetChild(0).GetComponent<SpriteRenderer>();
                if (sr != null && sr.color == targetColor)
                {
                    //Debug.Log(sr.gameObject.transform.parent.name);
                    if (!sr.gameObject.transform.parent.name.Equals("PerfectCircle"))
                    {
                        positionsToRemove.Add(new Vector2Int(x, y));
                    }
                }
            }
        }

        if (positionsToRemove.Count > 0)
        {
            StartCoroutine(RemoveAndFall(positionsToRemove));
        }
    }

    IEnumerator RemoveAndFall(List<Vector2Int> toRemove)
    {
        // 1. Törlés a gridbõl és játékobjektum törlése
        foreach (var pos in toRemove)
        {
            GameObject slice = gridRows[pos.y].row[pos.x];
            if (slice != null)
            {
                Destroy(slice);
                gridRows[pos.y].row[pos.x] = null;
            }
        }

        yield return new WaitForSeconds(0.2f); // pici szünet a törlés után

        // 2. Elem lehúzása
        for (int x = 0; x < gridWidth; x++)
        {
            int emptySpots = 0;

            for (int y = 0; y < gridHeight; y++)
            {
                if (gridRows[y].row[x] == null)
                {
                    emptySpots++;
                }
                else if (emptySpots > 0)
                {
                    GameObject slice = gridRows[y].row[x];
                    gridRows[y].row[x] = null;
                    gridRows[y - emptySpots].row[x] = slice;

                    // animált mozgás
                    StartCoroutine(MoveToPosition(slice.transform, new Vector2(x * cellSize, (y - emptySpots) * cellSize)));

                    var logic = slice.GetComponent<CircleSlice>();
                    logic.gridY = y - emptySpots;
                }
            }

            // 3. Új slice-okat a tetejére
            for (int i = 0; i < emptySpots; i++)
            {
                Vector2 spawnPos = new Vector2(x * cellSize, gridHeight * cellSize + i * cellSize); // pályán kívül
                GameObject newSlice = Instantiate(circleSlicePrefab, spawnPos, Quaternion.identity, transform);
                newSlice.GetComponent<CircleSlice>().InitSafeColor(gridRows);
                gridRows[gridHeight - emptySpots + i].row[x] = newSlice;

                // animált mozgás lefelé
                StartCoroutine(MoveToPosition(newSlice.transform, new Vector2(x * cellSize, (gridHeight - emptySpots + i) * cellSize)));

                var logic = newSlice.GetComponent<CircleSlice>();
                logic.gridX = x;
                logic.gridY = gridHeight - emptySpots + i;
            }
        }

        //yield return new WaitForSeconds(0.3f); // várunk az animációk után
        //CheckColors(); // újraellenõrzés lehetséges kombinációkra
    }

    IEnumerator MoveToPosition(Transform obj, Vector2 target)
    {
        activeMoveAnimations++;

        while (obj != null && Vector2.Distance(obj.position, target) > 0.01f)
        {
            obj.position = Vector2.MoveTowards(obj.position, target, fallSpeed * Time.deltaTime);
            yield return null;
        }

        if (obj != null)
        {
            obj.position = target;
        }

        activeMoveAnimations--;

        // Ha ez volt az utolsó mozgás, akkor újraellenõrzés
        if (activeMoveAnimations == 0)
        {
            yield return new WaitForSeconds(0.1f); // biztos ami biztos, pici szünet
            CheckColors();
        }
    }

    public void subCoinNumber()
    {
        coinNumber = coinNumber - 5;
        SetCoinText(coinNumber.ToString());
    }
}