// Adiciona a biblioteca de gerenciamento de cenas do Unity
using UnityEngine.SceneManagement;
using UnityEngine;

public class GerenciadorDeCenas : MonoBehaviour
{
    private string personagemSelecionadoTemporariamente;

    // Esta função será chamada pelos botões "Herói 1", "Herói 2", etc.
    public void SelecionarPersonagem(string nomeDoPersonagem)
    {
        personagemSelecionadoTemporariamente = nomeDoPersonagem;
        Debug.Log("Personagem selecionado temporariamente: " + nomeDoPersonagem);
    }
    // Esta função será chamada pelo botão "Iniciar"
    public void IniciarJogo()
    {
        SceneManager.LoadScene("SelecaoDePersonagem");
    }


    // Esta função será chamada pelo botão "Créditos"
    public void AbrirCreditos()
    {
        // Carrega a cena que tem o nome "Creditos"
        SceneManager.LoadScene("Creditos");
    }

    // Esta função será chamada pelo botão "Voltar" na tela de Créditos
    public void VoltarParaMenu()
    {
        // Carrega a cena que tem o nome "MenuPrincipal"
        SceneManager.LoadScene("MenuPrincipal");
    }

    // Esta função será chamada pelo botão "Sair"
    public void SairDoJogo()
    {
        // (Só funciona no jogo compilado, não no editor Unity)
        Debug.Log("Saindo do jogo...");
        Application.Quit();
    }

    public void ConfirmarSelecaoPersonagem()
    {
        // No futuro, aqui você salvará qual personagem foi escolhido
        Debug.Log("Personagem selecionado! Carregando próxima fase...");

        // Verifica se o jogador realmente selecionou alguém
        if (string.IsNullOrEmpty(personagemSelecionadoTemporariamente))
        {
            Debug.LogWarning("Nenhum personagem foi selecionado!");
            // (Opcional: mostrar uma mensagem de erro na tela)
            return;
        }

        // SALVA a escolha no nosso script persistente
        GameManager.instance.personagemEscolhido = personagemSelecionadoTemporariamente;

        // Log para vermos se funcionou
        Debug.Log("Personagem salvo no GameManager: " + GameManager.instance.personagemEscolhido);

        // Carrega a primeira fase do jogo
        SceneManager.LoadScene("Lobby1"); // (Vamos criar esta cena agora)

        // Quando tiver a Fase 1, você descomentará a linha abaixo:
        // SceneManager.LoadScene("Fase1");
    }
}