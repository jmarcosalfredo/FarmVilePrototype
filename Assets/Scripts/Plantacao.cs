using UnityEngine;

public class Plantacao : MonoBehaviour
{
    [HideInInspector] public SementeSO semente;

    private SpriteRenderer spriteRenderer;
    private float tempoDesdeUltimaFase;
    private int faseAtual = 0;

    public void IniciarPlantio(SementeSO novaSemente)
    {
        semente = novaSemente;
        faseAtual = 0;
        tempoDesdeUltimaFase = 0f;

        // Garante que o SpriteRenderer está no objeto
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }

        AtualizarSprite();
        Debug.Log("Plantado: " + semente.nome);
    }

    // Chamado pelo jogador para colher
    public int Colher()
    {
        if (EstaProntaParaColheita())
        {
            int valor = semente.valorColheita;
            Destroy(gameObject); // Remove a planta da cena
            Debug.Log("Colheita de " + semente.nome + "! Valor: " + valor);
            return valor;
        }
        Debug.Log("Ainda não está pronta para colher.");
        return 0;
    }

    // --- Lógica de Crescimento ---

    void Update()
    {
        if (semente == null) return;

        // Se a planta não estiver na fase final, ela continua crescendo
        if (!EstaProntaParaColheita())
        {
            tempoDesdeUltimaFase += Time.deltaTime;

            if (tempoDesdeUltimaFase >= semente.tempoPorFase)
            {
                AvancarFase();
                tempoDesdeUltimaFase = 0f;
            }
        }
    }

    private void AvancarFase()
    {
        faseAtual++;
        AtualizarSprite();

        if (EstaProntaParaColheita())
        {
            Debug.Log(semente.nome + " está pronto para colheita!");
        }
    }

    private void AtualizarSprite()
    {
        if (faseAtual < semente.fasesCrescimento.Length)
        {
            spriteRenderer.sprite = semente.fasesCrescimento[faseAtual];
        }
        else
        {
            // Garante que o Sprite final de colheita seja exibido mesmo se a faseAtual exceder o limite
            spriteRenderer.sprite = semente.fasesCrescimento[semente.fasesCrescimento.Length - 1];
        }
    }

    // --- Verificações ---

    public bool EstaProntaParaColheita()
    {
        // A planta está pronta se a fase atual for a última do array de Sprites
        return faseAtual >= semente.fasesCrescimento.Length - 1;
    }

    // Propriedade pública para expor faseAtual de forma somente leitura
    public int FaseAtual
    {
        get { return faseAtual; }
    }
}