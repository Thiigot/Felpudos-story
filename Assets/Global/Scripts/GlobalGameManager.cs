
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Global
{
    public class GlobalGameManager : MonoBehaviour
    {
        public static GlobalGameManager Instance { get; private set; }

        [Header("Configuração das fases")]
        [SerializeField] private int primeiraFaseIndex = 1;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        // Chamado pelo botão do Menu Principal.
        public void IniciarJogo()
        {
            CarregarCena(primeiraFaseIndex);
        }

        // Chamado pelos botões de próxima fase.
        public void ProximaFase()
        {
            int cenaAtual = SceneManager.GetActiveScene().buildIndex;

            int proximaCena = cenaAtual + 1;

            if (proximaCena >= SceneManager.sceneCountInBuildSettings)
            {
                Debug.Log("Todas as fases foram concluídas!");
                return;
            }

            CarregarCena(proximaCena);
        }

        private void CarregarCena(int indice)
        {
            if (indice < 0 || indice >= SceneManager.sceneCountInBuildSettings)
            {
                Debug.LogError("Build Index inválido: " + indice);
                return;
            }

            Time.timeScale = 1f;

            Debug.Log("Carregando cena com Build Index: " + indice);

            SceneManager.LoadScene(indice);
        }
        public void VoltarMenuInicial()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(0);
        }
    }
}
