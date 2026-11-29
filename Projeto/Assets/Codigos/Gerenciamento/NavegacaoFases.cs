using UnityEngine;
using UnityEngine.SceneManagement;

public class NavegacaoFases : MonoBehaviour
{
    // Guardam o estado entre trocas de cena
    public static bool abrirSelecaoFasesAoIniciar = false;
    public static string ultimaFaseJogada = "";

    [Header("Configuração da Cena Atual")]
    public string nomeCenaMenu = "Menu";
    public string nomeCenaGUI = "GUIad";
    [Tooltip("Marque esta caixinha APENAS nas cenas das fases (Pulmão, Pele, Corrente, etc.)")]
    public bool ehCenaDeFase = false;

    [Header("Painéis (Preencher APENAS na cena Menu)")]
    public GameObject painelMenuPrincipal;
    public GameObject painelSelecaoFases;

    void Awake()
    {
        // Salva o nome exato desta cena de fase para o botão "Tentar Novamente"
        if (ehCenaDeFase)
        {
            ultimaFaseJogada = gameObject.scene.name;
        }
    }

    void Start()
    {
        // Na cena Menu, decide qual painel deve aparecer aberto
        if (painelMenuPrincipal != null || painelSelecaoFases != null)
        {
            if (abrirSelecaoFasesAoIniciar)
            {
                abrirSelecaoFasesAoIniciar = false;
                AbrirPainelSelecaoFases();
            }
            else
            {
                VoltarParaMenuPrincipal();
            }
        }
    }

    // BOTÃO 1: "Menu principal" (Tela de Derrota / Pause) -> Abre o painel inicial (Jogar, Opções, etc.)
    public void IrParaMenuPrincipal()
    {
        Time.timeScale = 1f;
        abrirSelecaoFasesAoIniciar = false;
        SceneManager.LoadScene(nomeCenaMenu, LoadSceneMode.Single);
    }

    // BOTÃO 2: "Tentar Novamente" (Tela de Derrota / Pause) -> Reinicia a fase + GUIad
    public void TentarNovamente()
    {
        Time.timeScale = 1f;

        string cenaParaRecarregar = !string.IsNullOrEmpty(ultimaFaseJogada)
            ? ultimaFaseJogada
            : SceneManager.GetActiveScene().name;

        SceneManager.LoadScene(cenaParaRecarregar, LoadSceneMode.Single);

        if (!string.IsNullOrEmpty(nomeCenaGUI))
        {
            SceneManager.LoadScene(nomeCenaGUI, LoadSceneMode.Additive);
        }
    }

    // BOTÃO 3: "Continuar" (Tela de Vitória) -> Volta para o Menu direto no painel de Seleção de Fases
    public void VoltarParaSelecaoDeFases()
    {
        Time.timeScale = 1f;
        abrirSelecaoFasesAoIniciar = true;
        SceneManager.LoadScene(nomeCenaMenu, LoadSceneMode.Single);
    }

    // --- Controle interno dos painéis dentro da cena Menu ---

    public void AbrirPainelSelecaoFases()
    {
        if (painelMenuPrincipal != null) painelMenuPrincipal.SetActive(false);
        if (painelSelecaoFases != null) painelSelecaoFases.SetActive(true);
    }

    public void VoltarParaMenuPrincipal()
    {
        if (painelSelecaoFases != null) painelSelecaoFases.SetActive(false);
        if (painelMenuPrincipal != null) painelMenuPrincipal.SetActive(true);
    }

    // BOTÃO 4: "Sair" (Menu Principal) -> Fecha o jogo no .exe ou para o Play no Editor
    public void SairDoJogo()
    {
        Debug.Log("Saindo do BioGuardians...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}