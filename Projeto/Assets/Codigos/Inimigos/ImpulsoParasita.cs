using UnityEngine;

[RequireComponent(typeof(Inimigo))]
public class ImpulsoParasita : MonoBehaviour
{
    private Inimigo inimigo;
    private Vector2 velocidadeAtual;
    private float tempoRestante;
    private bool ativo = false;

    void Awake()
    {
        inimigo = GetComponent<Inimigo>();
    }

    public void Iniciar(Vector2 impulsoInicial, float duracao)
    {
        velocidadeAtual = impulsoInicial;
        tempoRestante = duracao;
        ativo = true;

        if (inimigo != null)
        {
            inimigo.enabled = false;
        }
    }

    void Update()
    {
        if (!ativo) return;

        if (inimigo != null && inimigo.EstaMorto)
        {
            FinalizarImpulso();
            return;
        }

        transform.position += (Vector3)(velocidadeAtual * Time.deltaTime);
        velocidadeAtual = Vector2.Lerp(velocidadeAtual, Vector2.zero, Time.deltaTime * 6f);

        tempoRestante -= Time.deltaTime;
        if (tempoRestante <= 0f)
        {
            FinalizarImpulso();
        }
    }

    private void FinalizarImpulso()
    {
        ativo = false;
        if (inimigo != null && !inimigo.EstaMorto)
        {
            inimigo.enabled = true;
        }
        Destroy(this);
    }
}