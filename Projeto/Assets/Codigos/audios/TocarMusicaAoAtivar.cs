using UnityEngine;

public class TocarMusicaAoAtivar : MonoBehaviour
{
    [Header("Música do Painel")]
    public AudioClip musica;
    [Tooltip("Desmarque se for uma fanfarra curta que toca só uma vez.")]
    public bool repetirEmLoop = false;

    void OnEnable()
    {
        if (AudioManager.Instancia != null && musica != null)
        {
            AudioManager.Instancia.TocarMusica(musica, repetirEmLoop);
        }
    }
}