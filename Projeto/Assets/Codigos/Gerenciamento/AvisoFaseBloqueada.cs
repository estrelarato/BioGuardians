using UnityEngine;

public class AvisoFaseBloqueada : MonoBehaviour
{
    [Header("Painel de Aviso (Pop-up)")]
    public GameObject painelAvisoBeta;

    [Header("Áudio (Opcional)")]
    public AudioClip somClique;

    void Start()
    {
        // Garante que o aviso comece fechado ao entrar no menu
        if (painelAvisoBeta != null)
        {
            painelAvisoBeta.SetActive(false);
        }
    }

    // Ligar no OnClick() do botão da fase do Cérebro
    public void AbrirAviso()
    {
        TocarSom();
        if (painelAvisoBeta != null)
        {
            painelAvisoBeta.SetActive(true);
        }
    }

    // Ligar no OnClick() do botão "Fechar / OK" dentro do painel
    public void FecharAviso()
    {
        TocarSom();
        if (painelAvisoBeta != null)
        {
            painelAvisoBeta.SetActive(false);
        }
    }

    private void TocarSom()
    {
        if (AudioManager.Instancia != null && somClique != null)
        {
            AudioManager.Instancia.TocarSomUI(somClique);
        }
    }
}