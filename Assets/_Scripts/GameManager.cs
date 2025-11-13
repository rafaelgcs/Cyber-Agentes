using UnityEngine;

// Este é um "Singleton", um script que garante que só existe UMA instância dele no jogo.
public class GameManager : MonoBehaviour
{
    // A instância estática (global)
    public static GameManager instance;

    // A informação que queremos guardar
    public string personagemEscolhido;

    // Esta função roda ANTES do Start
    void Awake()
    {
        // Se a "instance" ainda não existe...
        if (instance == null)
        {
            // ...esta é a instância.
            instance = this;
            // E mandamos o Unity não destruir este objeto ao carregar novas cenas.
            DontDestroyOnLoad(gameObject);
        }
        // Mas se uma "instance" já existe (ex: voltamos ao menu)...
        else
        {
            // ...destruímos esta cópia duplicada para manter apenas a original.
            Destroy(gameObject);
        }
    }
}