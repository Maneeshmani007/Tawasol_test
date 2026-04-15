using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager inst;

    [Header("UI")]
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI gameOverScoreText;

    [Header("Prefabs")]
    [SerializeField] GameObject playerPrefab;
    [SerializeField] GameObject ghostPrefab;

    [Header("References")]
    [SerializeField] GroundSpawner groundSpawner;

    GameObject player;
    GameObject ghost;
    PlayerMovement playerMovement;

    int coinScore = 0;
    float distanceScore = 0f;
    float startZ;

    private void Awake()
    {
        inst = this;
    }

    private void Start()
    {
        SpawnPlayerAndGhost();
    }

    [SerializeField] float spawnForwardOffset = 5f; // 👈 adjust in inspector

    void SpawnPlayerAndGhost()
    {
        Vector3 baseSpawn = groundSpawner.GetPlayerSpawnPosition();

        // 🔥 Move spawn forward to avoid tile edge collision
        Vector3 spawnPos = baseSpawn + Vector3.forward * spawnForwardOffset;

        // 🟢 Player
        player = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
        playerMovement = player.GetComponent<PlayerMovement>();

        groundSpawner.SetPlayer(player.transform);

        // 🔥 Update startZ AFTER offset
        startZ = player.transform.position.z;

        // 🔵 Ghost (side + forward offset)
        Vector3 ghostPos = spawnPos + new Vector3(-4f, 0.5f, 0);

        ghost = Instantiate(ghostPrefab, ghostPos, Quaternion.identity);

        GhostController ghostController = ghost.GetComponent<GhostController>();
        if (ghostController != null)
        {
            ghostController.Init();
        }
    }

    private void Update()
    {
        UpdateDistanceScore();
        UpdateScoreUI();
    }

    // 🔥 COIN SCORE
    public void IncrementScore()
    {
        coinScore++;

        if (playerMovement != null)
        {
            playerMovement.forwardSpeed += playerMovement.speedIncreasePerPoint;
        }
    }

    // 🔥 DISTANCE SCORE
    void UpdateDistanceScore()
    {
        if (player == null) return;

        distanceScore = player.transform.position.z - startZ;
    }

    // 🔥 TOTAL SCORE UI
    void UpdateScoreUI()
    {
        int totalScore = coinScore + Mathf.FloorToInt(distanceScore);
        scoreText.text = "SCORE: " + totalScore;
    }

    // 🔥 GAME OVER SCORE
    public void ShowFinalScore()
    {
        int totalScore = coinScore + Mathf.FloorToInt(distanceScore);

        gameOverScoreText.text =
            "COINS: " + coinScore + "\n" +
            "DISTANCE: " + Mathf.FloorToInt(distanceScore) + "\n" +
            "TOTAL: " + totalScore;
    }

    public Transform GetPlayerTransform()
    {
        return player != null ? player.transform : null;
    }

    public Transform GetGhostTransform()
    {
        return ghost != null ? ghost.transform : null;
    }
}