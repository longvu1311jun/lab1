using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Tetromino Prefabs")]
    public GameObject[] tetrominoes;

    [Header("References")]
    public TetrisGrid grid;
    public TMP_Text scoreText;
    public TMP_Text levelText;

    [Header("Spawn Settings")]
    public Vector3 spawnPosition = new Vector3(5, 19, 0);

    [Header("Speed Settings")]
    public float normalFallFrequency = 0.9f;
    public float fastFallFrequency = 0.065f;
    public float speedUpPerLevel = 0.07f;
    public float minNormalFallFrequency = 0.15f;
    public float minFastFallFrequency = 0.02f;

    private GameObject currentTetromino;
    private float movementFrequency;
    private float previousTime;

    private int score = 0;
    private int level = 1;

    void Start()
    {
        UpdateUI();
        movementFrequency = GetNormalFallFrequency();
        SpawnTetromino();
    }

    void Update()
    {
        if (currentTetromino == null) return;

        UserInput();
        AutoFall();
    }

    private void UserInput()
    {
        movementFrequency = Input.GetKey(KeyCode.DownArrow)
            ? GetFastFallFrequency()
            : GetNormalFallFrequency();

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            MoveTetromino(Vector3.left);
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            MoveTetromino(Vector3.right);
        }

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            RotateTetromino();
        }
    }

    private void AutoFall()
    {
        if (Time.time - previousTime < movementFrequency) return;

        currentTetromino.transform.position += Vector3.down;

        if (IsValidPosition())
        {
            previousTime = Time.time;
        }
        else
        {
            currentTetromino.transform.position += Vector3.up;
            LockTetromino();
        }
    }

    private void MoveTetromino(Vector3 direction)
    {
        currentTetromino.transform.position += direction;

        if (!IsValidPosition())
        {
            currentTetromino.transform.position -= direction;
        }
    }

    private void RotateTetromino()
    {
        currentTetromino.transform.Rotate(0, 0, 90);

        if (!IsValidPosition())
        {
            currentTetromino.transform.Rotate(0, 0, -90);
        }
    }

    private bool IsValidPosition()
    {
        if (grid == null)
        {
            Debug.LogError("Chưa gán Grid vào GameManager.");
            return false;
        }

        return grid.IsValidPosition(currentTetromino.transform);
    }

    private void LockTetromino()
    {
        grid.UpdateGrid(currentTetromino.transform);

        int clearedRows = grid.ClearFullRows();

        if (clearedRows > 0)
        {
            AddScore(clearedRows);
        }

        SpawnTetromino();
    }

    private void SpawnTetromino()
    {
        if (tetrominoes == null || tetrominoes.Length == 0)
        {
            Debug.LogWarning("Chưa gán tetrominoes trong Inspector.");
            return;
        }

        int randomIndex = Random.Range(0, tetrominoes.Length);
        currentTetromino = Instantiate(
            tetrominoes[randomIndex],
            spawnPosition,
            Quaternion.identity
        );

        if (!IsValidPosition())
        {
            Debug.Log("Game Over");
            enabled = false;
        }

        previousTime = Time.time;
    }

    private void AddScore(int clearedRows)
    {
        score += clearedRows * 10;

        int newLevel = (score / 100) + 1;
        if (newLevel > level)
        {
            level = newLevel;
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;

        if (levelText != null)
            levelText.text = "Level: " + level;
    }

    private float GetNormalFallFrequency()
    {
        return Mathf.Max(minNormalFallFrequency, normalFallFrequency - (level - 1) * speedUpPerLevel);
    }

    private float GetFastFallFrequency()
    {
        return Mathf.Max(minFastFallFrequency, fastFallFrequency - (level - 1) * 0.005f);
    }
}