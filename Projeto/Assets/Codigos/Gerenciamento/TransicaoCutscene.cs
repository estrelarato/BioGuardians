using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class TransicaoCutscene : MonoBehaviour
{
    [Header("Próxima Cena (Fase Destino)")]
    [Tooltip("Digite o nome exato da fase que abre depois desta cutscene (ex: Cena 1)")]
    public string nomeProximaCena;

    [Header("Avanço Automático (Opcional)")]
    [Tooltip("Se maior que 0, avança sozinho após esses segundos. Deixe 0 se usar botão.")]
    public float avancarAutomaticoEmSegundos = 0f;

    [Tooltip("Arraste o VideoPlayer aqui se quiser avançar automaticamente quando o vídeo acabar.")]
    public VideoPlayer videoPlayer;

    private bool jaCarregou = false;

    void Start()
    {
        Time.timeScale = 1f;

        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached += AoTerminarVideo;
        }

        if (avancarAutomaticoEmSegundos > 0f)
        {
            Invoke(nameof(IrParaProximaCena), avancarAutomaticoEmSegundos);
        }
    }

    private void AoTerminarVideo(VideoPlayer vp)
    {
        IrParaProximaCena();
    }

    // Ligar este método no botão "Continuar" ou "Pular" da cutscene
    public void IrParaProximaCena()
    {
        if (jaCarregou || string.IsNullOrEmpty(nomeProximaCena)) return;
        jaCarregou = true;

        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeProximaCena);
    }

    void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= AoTerminarVideo;
        }
    }
}