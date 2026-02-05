using UnityEngine;

public class Spawner : MonoBehaviour
{
    public static Spawner Instance;

    [Header("Settings")]
    public GameObject[] tetrominoPrefabs;
    public Transform spawnPoint;

    // Keep track of the active piece
    private Tetromino currentTetromino;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Give the GameManager a moment to initialize before spawning
        SpawnNext();
    }

    public void SpawnNext()
    {
        int index = Random.Range(0, tetrominoPrefabs.Length);

        GameObject go = Instantiate(
            tetrominoPrefabs[index],
            spawnPoint.position,
            Quaternion.identity
        );

        currentTetromino = go.GetComponent<Tetromino>();

        // IMPORTANT: Tell the GameManager to take control of this new piece
        GameManager.Instance.SetActiveTetromino(currentTetromino);
    }

    // Call this from GameManager when a piece locks/turns to sand
    public void ClearCurrent()
    {
        currentTetromino = null;
    }
}