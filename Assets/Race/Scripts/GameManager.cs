using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Race
{

    public class GameManager : MonoBehaviour
    {

        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject gameWinPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private EnemySpawn enemySpawn;

        //[SerializeField] private BossSpawn bossSpawner;

        private bool isPaused = false;
        private bool isGameOver = false;
        private bool hasWon = false;
        private int score = 0;

        #region pause
        private void Update()
        {
            if (Keyboard.current != null &&
                Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                TogglePause();
            }
        }
        public void TogglePause()
        {
            // Não permite pausar ou retomar após o fim do jogo.
            if (isGameOver || hasWon)
                return;

            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
        public void ResumeGame()
        {
            if (!isPaused)
                return;

            isPaused = false;
            Time.timeScale = 1f;

            if (pausePanel != null)
                pausePanel.SetActive(false);
        }
        public void PauseGame()
        {
            if (isGameOver || hasWon || isPaused)
                return;

            isPaused = true;
            Time.timeScale = 0f;

            if (pausePanel != null)
                pausePanel.SetActive(true);
        }
        #endregion

        #region game over / restart
        public void GameOver()
        {
            if (isGameOver || hasWon)
                return;
            isGameOver = true;

            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);

            Time.timeScale = 0f;
        }

        public void GameWin()
        {
            if (isGameOver || hasWon)
                return;
            hasWon = true;

            if (gameWinPanel != null)
                gameWinPanel.SetActive(true);

            //Time.timeScale = 0f;
        }

        public bool HasWon()
        {
            return hasWon;
        }
        public void RestartGame()
        {
            Time.timeScale = 1f;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }

        #endregion

        #region points
        public void PointUP()
        {
            if (isGameOver || hasWon)
                return;

            score++;
            UpdateScoreUI();
            if (score >= 10)
            {
                GameWin();

            }
            else if(score >= 7)
            {
                enemySpawn.spawnRate = 2;
            }
            else if (score >= 5)
            {
                enemySpawn.spawnRate = 3;

            }
        }
        private void UpdateScoreUI()
        {
            if (scoreText != null)
                scoreText.text = score.ToString();
        }
        #endregion

        
    }

}