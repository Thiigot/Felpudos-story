
using UnityEngine;

namespace Global
{
    public class NextLevelButton : MonoBehaviour
    {
        public void IniciarJogo()
        {
            if (GlobalGameManager.Instance == null)
            {
                Debug.LogError("GlobalGameManager não encontrado!");
                return;
            }

            GlobalGameManager.Instance.IniciarJogo();
        }

        public void AvancarFase()
        {
            if (GlobalGameManager.Instance == null)
            {
                Debug.LogError("GlobalGameManager não encontrado!");
                return;
            }

            GlobalGameManager.Instance.ProximaFase();
        }

        public void VoltarMenuInicial()
        {
            GlobalGameManager.Instance.VoltarMenuInicial();
        }
    }
}
