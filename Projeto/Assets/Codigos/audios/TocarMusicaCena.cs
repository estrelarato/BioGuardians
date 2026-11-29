using UnityEngine;

public class TocarMusicaCena : MonoBehaviour
{
    [Header("Música desta Cena")]
    public AudioClip musicaDaCena;
    public bool repetirEmLoop = true;

    [Header("Cutscene em Vídeo (com áudio próprio)")]
    [Tooltip("Marque se esta cena for um vídeo com som embutido e quiser silenciar a música anterior.")]
    public bool pararMusicaAoEntrar = false;

    void Start()
    {
        if (AudioManager.Instancia == null) return;

        if (pararMusicaAoEntrar)
        {
            AudioManager.Instancia.PararMusica();
            return;
        }

        if (musicaDaCena != null)
        {
            AudioManager.Instancia.TocarMusica(musicaDaCena, repetirEmLoop);
        }
    }
}