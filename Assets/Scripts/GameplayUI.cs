using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class GameplayUI : MonoBehaviour
{
    [SerializeField] private PlayerHealth player;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject gameOver;
    [SerializeField] private Button restart;

    private void Awake()
    {
        player.Died += ShowGameOver;
        restart.onClick.AddListener(Restart);
    }

    private void Update()
    {
        scoreText.SetText("VIDA {0}/{1}    MONEDAS {2}    PUNTOS {3}    CAÍDAS {4}",
            player.CurrentHealth, player.MaxHealth, player.Coins, player.Score, player.Falls);
    }

    private void OnDestroy()
    {
        player.Died -= ShowGameOver;
        restart.onClick.RemoveListener(Restart);
        if (gameOver.activeSelf)
            Time.timeScale = 1f;
    }

    private void ShowGameOver()
    {
        gameOver.SetActive(true);
        Time.timeScale = 0f;
    }

    private void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameObject.scene.name);
    }
}
