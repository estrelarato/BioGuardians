using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Inimigo))]
public class BossSARM : MonoBehaviour
{
    [Header("Configurações de Áudio e Visual")]
    public AudioClip musicaBoss;
    public SpriteRenderer spriteRenderer;
    public Color corNormal = Color.white;
    public Color corBiofilme = new Color(1f, 0.85f, 0.2f, 1f);

    [Header("Mutação (< 50% de Vida - Troca de Tipo)")]
    public Color corMutada = new Color(0.35f, 1f, 0.35f, 1f);
    [Tooltip("Valores > 1 = toma mais dano (fraqueza). Valores < 1 = toma menos dano (resistência).")]
    public float resFagocitoMutada = 0.5f;
    public float resEnzimaticoMutada = 1.5f;
    private bool estaMutada = false;

    [Header("Passiva: Escudo de Biofilme")]
    public float intervaloBiofilme = 15f;
    public float duracaoBiofilme = 5f;
    public float resistenciaComBiofilme = 0.1f;

    [Header("Ativa 1: Leucocidina (Nuvem Tóxica Procedural)")]
    public float intervaloToxina = 8f;
    public float raioToxina = 3f;
    public float duracaoStunTropas = 2f;
    public Color corNuvemToxica = new Color(0.65f, 0.15f, 0.85f, 0.65f);
    public float duracaoVisualNuvem = 1.2f;
    public int ordemCamadaNuvem = 12;

    [Header("Ativa 2: Estrondo e Parasitas (50%, 40%, 30%, 20%, 10%)")]
    [Tooltip("Arraste o Prefab do Parasita (com script Inimigo configurado com vida baixa e velocidade alta)")]
    public GameObject prefabParasita;
    public int parasitasPorOnda = 6;
    public float forcaEstrondo = 4.5f;
    public float duracaoEspalhamento = 0.4f;
    public Color corOndaEstrondo = new Color(0.4f, 1f, 0.4f, 0.75f);

    private readonly float[] gatilhosDeVida = { 0.50f, 0.40f, 0.30f, 0.20f, 0.10f };
    private bool[] ondasJaDisparadas;

    private Inimigo inimigo;
    private float resFagocitoOriginal;
    private float resEnzimaticoOriginal;
    private Vector3 escalaOriginal;

    private float timerBiofilme;
    private float timerToxina;
    private bool biofilmeAtivo = false;

    private static Sprite spriteNuvemCache;

    void Awake()
    {
        inimigo = GetComponent<Inimigo>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        escalaOriginal = transform.localScale;
        ondasJaDisparadas = new bool[gatilhosDeVida.Length];
    }

    void Start()
    {
        resFagocitoOriginal = inimigo.resistenciaFagocito;
        resEnzimaticoOriginal = inimigo.resistenciaEnzimatico;

        timerBiofilme = intervaloBiofilme * 0.5f;
        timerToxina = intervaloToxina;

        if (AudioManager.Instancia != null && musicaBoss != null)
        {
            AudioManager.Instancia.TocarMusica(musicaBoss);
        }
    }

    void Update()
    {
        if (inimigo.EstaMorto) return;

        // 1. Verifica gatilhos de Mutação (< 50%) e das 5 ondas de Parasitas
        VerificarMarcosDeVida();

        // 2. Escudo de Biofilme
        if (!biofilmeAtivo)
        {
            timerBiofilme -= Time.deltaTime;
            if (timerBiofilme <= 0f)
            {
                StartCoroutine(AtivarBiofilme());
            }
        }

        // 3. Toxina Leucocidina
        timerToxina -= Time.deltaTime;
        if (timerToxina <= 0f)
        {
            LiberarLeucocidina();
            timerToxina = intervaloToxina;
        }
    }

    private void VerificarMarcosDeVida()
    {
        if (inimigo.vidaMaxima <= 0f) return;

        float porcentagemVida = inimigo.vidaAtual / inimigo.vidaMaxima;

        // Mutação ao chegar em 50% ou menos
        if (!estaMutada && porcentagemVida <= 0.50f)
        {
            AtivarMutacao();
        }

        // Dispara as 5 rodadas de parasitas (50%, 40%, 30%, 20%, 10%) sem pular nenhuma
        for (int i = 0; i < gatilhosDeVida.Length; i++)
        {
            if (!ondasJaDisparadas[i] && porcentagemVida <= gatilhosDeVida[i])
            {
                ondasJaDisparadas[i] = true;
                ExecutarEstrondoESpawnarParasitas();
            }
        }
    }

    private void AtivarMutacao()
    {
        estaMutada = true;

        // Atualiza as referências base para que o Biofilme não desfaça a mutação ao acabar
        corNormal = corMutada;
        resFagocitoOriginal = resFagocitoMutada;
        resEnzimaticoOriginal = resEnzimaticoMutada;

        if (!biofilmeAtivo)
        {
            inimigo.resistenciaFagocito = resFagocitoMutada;
            inimigo.resistenciaEnzimatico = resEnzimaticoMutada;

            if (spriteRenderer != null)
                spriteRenderer.color = corMutada;
        }
    }

    private void ExecutarEstrondoESpawnarParasitas()
    {
        // Efeito visual do estrondo (pulso na escala + onda expansiva)
        StopCoroutine(nameof(AnimarPulsoEstrondo));
        StartCoroutine(nameof(AnimarPulsoEstrondo));
        CriarVisualOndaEstrondo();

        if (prefabParasita == null) return;

        float passoAngulo = 360f / parasitasPorOnda;

        for (int i = 0; i < parasitasPorOnda; i++)
        {
            float anguloGraus = (i * passoAngulo) + Random.Range(-15f, 15f);
            float rad = anguloGraus * Mathf.Deg2Rad;
            Vector2 direcao = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)).normalized;

            GameObject novoParasita = Instantiate(prefabParasita, transform.position, Quaternion.identity);

            Inimigo scriptParasita = novoParasita.GetComponent<Inimigo>();
            if (scriptParasita != null)
            {
                scriptParasita.DefinirCaminho(inimigo.pontosCaminho, inimigo.IndicePontoAtual);
            }

            ImpulsoParasita impulso = novoParasita.AddComponent<ImpulsoParasita>();
            impulso.Iniciar(direcao * forcaEstrondo, duracaoEspalhamento);
        }
    }

    private IEnumerator AnimarPulsoEstrondo()
    {
        transform.localScale = escalaOriginal * 1.25f;
        float t = 0f;
        while (t < 0.25f)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(escalaOriginal * 1.25f, escalaOriginal, t / 0.25f);
            yield return null;
        }
        transform.localScale = escalaOriginal;
    }

    private void CriarVisualOndaEstrondo()
    {
        GameObject objOnda = new GameObject("OndaEstrondoSARM");
        objOnda.transform.position = transform.position;

        SpriteRenderer sr = objOnda.AddComponent<SpriteRenderer>();
        sr.sprite = ObterSpriteNuvem();
        sr.color = corOndaEstrondo;
        sr.sortingOrder = ordemCamadaNuvem;

        if (spriteRenderer != null)
        {
            sr.sortingLayerID = spriteRenderer.sortingLayerID;
        }

        StartCoroutine(AnimarOndaEstrondo(objOnda, sr));
    }

    private IEnumerator AnimarOndaEstrondo(GameObject objOnda, SpriteRenderer sr)
    {
        float diametroFinal = forcaEstrondo * 1.6f;
        Vector3 escalaInicial = Vector3.one * 0.3f;
        Vector3 escalaFinal = Vector3.one * diametroFinal;

        float tempo = 0f;
        float duracao = 0.35f;

        while (tempo < duracao)
        {
            if (objOnda == null) yield break;

            tempo += Time.deltaTime;
            float t = tempo / duracao;

            objOnda.transform.localScale = Vector3.Lerp(escalaInicial, escalaFinal, 1f - Mathf.Pow(1f - t, 3f));
            float alpha = Mathf.Lerp(corOndaEstrondo.a, 0f, t);
            sr.color = new Color(corOndaEstrondo.r, corOndaEstrondo.g, corOndaEstrondo.b, alpha);

            yield return null;
        }

        if (objOnda != null) Destroy(objOnda);
    }

    private IEnumerator AtivarBiofilme()
    {
        biofilmeAtivo = true;

        inimigo.resistenciaFagocito = resistenciaComBiofilme;
        inimigo.resistenciaEnzimatico = resistenciaComBiofilme;

        EfeitoLento lento = GetComponent<EfeitoLento>();
        if (lento != null) Destroy(lento);

        if (spriteRenderer != null) spriteRenderer.color = corBiofilme;

        yield return new WaitForSeconds(duracaoBiofilme);

        inimigo.resistenciaFagocito = resFagocitoOriginal;
        inimigo.resistenciaEnzimatico = resEnzimaticoOriginal;

        if (spriteRenderer != null) spriteRenderer.color = corNormal;

        biofilmeAtivo = false;
        timerBiofilme = intervaloBiofilme;
    }

    private void LiberarLeucocidina()
    {
        CriarVisualNuvemToxica();

        Collider2D[] atingidos = Physics2D.OverlapCircleAll(transform.position, raioToxina);
        foreach (Collider2D col in atingidos)
        {
            TropaNeutrofila neutrofila = col.GetComponentInParent<TropaNeutrofila>();
            if (neutrofila != null)
            {
                Destroy(neutrofila.gameObject);
                continue;
            }

            TropaBasofila basofila = col.GetComponentInParent<TropaBasofila>();
            if (basofila != null)
            {
                StartCoroutine(AtordoarComponente(basofila, duracaoStunTropas));
            }

            TropaEosinofila eosinofila = col.GetComponentInParent<TropaEosinofila>();
            if (eosinofila != null)
            {
                StartCoroutine(AtordoarComponente(eosinofila, duracaoStunTropas));
            }
        }
    }

    private void CriarVisualNuvemToxica()
    {
        GameObject objNuvem = new GameObject("NuvemLeucocidina");
        objNuvem.transform.position = transform.position;

        SpriteRenderer sr = objNuvem.AddComponent<SpriteRenderer>();
        sr.sprite = ObterSpriteNuvem();
        sr.color = corNuvemToxica;
        sr.sortingOrder = ordemCamadaNuvem;

        if (spriteRenderer != null)
        {
            sr.sortingLayerID = spriteRenderer.sortingLayerID;
        }

        StartCoroutine(AnimarNuvemToxica(objNuvem, sr));
    }

    private IEnumerator AnimarNuvemToxica(GameObject objNuvem, SpriteRenderer sr)
    {
        float diametroFinal = raioToxina * 2f;
        Vector3 escalaInicial = Vector3.one * (diametroFinal * 0.2f);
        Vector3 escalaFinal = Vector3.one * diametroFinal;

        float tempo = 0f;
        while (tempo < duracaoVisualNuvem)
        {
            if (objNuvem == null) yield break;

            tempo += Time.deltaTime;
            float t = tempo / duracaoVisualNuvem;

            float tCurva = 1f - Mathf.Pow(1f - t, 3f);
            objNuvem.transform.localScale = Vector3.Lerp(escalaInicial, escalaFinal, tCurva);

            float alpha = Mathf.Lerp(corNuvemToxica.a, 0f, t * t);
            sr.color = new Color(corNuvemToxica.r, corNuvemToxica.g, corNuvemToxica.b, alpha);

            yield return null;
        }

        if (objNuvem != null) Destroy(objNuvem);
    }

    private static Sprite ObterSpriteNuvem()
    {
        if (spriteNuvemCache != null) return spriteNuvemCache;

        int tamanho = 128;
        Texture2D tex = new Texture2D(tamanho, tamanho, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;

        float centro = (tamanho - 1) * 0.5f;
        float raio = tamanho * 0.5f;

        for (int y = 0; y < tamanho; y++)
        {
            for (int x = 0; x < tamanho; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(centro, centro));
                if (dist <= raio)
                {
                    float normDist = dist / raio;
                    float ruido = Mathf.PerlinNoise(x * 0.08f, y * 0.08f);
                    float bordaGasosa = Mathf.Clamp01((1f - normDist) * (0.65f + ruido * 0.7f));
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, bordaGasosa));
                }
                else
                {
                    tex.SetPixel(x, y, Color.clear);
                }
            }
        }

        tex.Apply();
        spriteNuvemCache = Sprite.Create(tex, new Rect(0, 0, tamanho, tamanho), new Vector2(0.5f, 0.5f), tamanho);
        return spriteNuvemCache;
    }

    private IEnumerator AtordoarComponente(MonoBehaviour tropa, float tempo)
    {
        if (tropa == null || !tropa.enabled) yield break;
        tropa.enabled = false;
        yield return new WaitForSeconds(tempo);
        if (tropa != null) tropa.enabled = true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, raioToxina);
    }
}