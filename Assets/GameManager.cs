using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject winPanel;      // Assign your WinPanel UI here
    private EnemyHealth[] enemies;
    private bool hasWon = false;

    void Start()
    {
        // Cache all enemies at the start
        enemies = FindObjectsOfType<EnemyHealth>();

        // Hide win panel at start
        if (winPanel != null)
            winPanel.SetActive(false);
    }

    void Update()
    {
        if (!hasWon && AllEnemiesDead())
        {
            hasWon = true;
            ShowWinScreen();
        }
    }

    bool AllEnemiesDead()
    {
        foreach (EnemyHealth enemy in enemies)
        {
            if (enemy != null && !enemy.isDead)
                return false;
        }
        return true;
    }

    void ShowWinScreen()
    {
        if (winPanel != null)
            winPanel.SetActive(true);
        
        Debug.Log("🎉 All enemies defeated! You win!");
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
