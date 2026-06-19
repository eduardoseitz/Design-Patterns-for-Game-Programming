using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class AsteroidGameManager : MonoBehaviour
{
    public static AsteroidGameManager Instance;

    [SerializeField] private InputActionReference restartInput;

    private void Awake()
    {
        if (!Instance)
            Instance = this;
        else if (Instance != this)
            Destroy(this.gameObject);
    }

    private void Update()
    {
        if (restartInput.action.WasPressedThisFrame())
            RestartGame();
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    
    public void GameOver()
    {
        Time.timeScale = 0;
    }
}
