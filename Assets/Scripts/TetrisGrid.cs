using UnityEngine;

public class TetrisGrid : MonoBehaviour
{
    public static int width = 10;
    public static int height = 20;

    public static Transform[,] grid = new Transform[width, height];

    public bool IsValidPosition(Transform tetromino)
    {
        foreach (Transform child in tetromino)
        {
            Vector2 pos = Round(child.position);

            if (!InsideBorder(pos))
            {
                return false;
            }

            if (pos.y < height)
            {
                if (grid[(int)pos.x, (int)pos.y] != null &&
                    grid[(int)pos.x, (int)pos.y].parent != tetromino)
                {
                    return false;
                }
            }
        }

        return true;
    }

    public void UpdateGrid(Transform tetromino)
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (grid[x, y] != null && grid[x, y].parent == tetromino)
                {
                    grid[x, y] = null;
                }
            }
        }

        foreach (Transform child in tetromino)
        {
            Vector2 pos = Round(child.position);

            if (pos.y < height)
            {
                grid[(int)pos.x, (int)pos.y] = child;
            }
        }
    }

    public int ClearFullRows()
    {
        int clearedRows = 0;

        for (int y = 0; y < height; y++)
        {
            if (IsFullRow(y))
            {
                DeleteRow(y);
                DecreaseRowsAbove(y);
                y--;
                clearedRows++;
            }
        }

        return clearedRows;
    }

    bool IsFullRow(int y)
    {
        for (int x = 0; x < width; x++)
        {
            if (grid[x, y] == null)
            {
                return false;
            }
        }
        return true;
    }

    void DeleteRow(int y)
    {
        for (int x = 0; x < width; x++)
        {
            Destroy(grid[x, y].gameObject);
            grid[x, y] = null;
        }
    }

    void DecreaseRowsAbove(int y)
    {
        for (int i = y + 1; i < height; i++)
        {
            DecreaseRow(i);
        }
    }

    void DecreaseRow(int y)
    {
        for (int x = 0; x < width; x++)
        {
            if (grid[x, y] != null)
            {
                grid[x, y - 1] = grid[x, y];
                grid[x, y] = null;
                grid[x, y - 1].position += Vector3.down;
            }
        }
    }

    bool InsideBorder(Vector2 pos)
    {
        return ((int)pos.x >= 0 &&
                (int)pos.x < width &&
                (int)pos.y >= 0);
    }

    Vector2 Round(Vector2 pos)
    {
        return new Vector2(Mathf.Round(pos.x), Mathf.Round(pos.y));
    }
}