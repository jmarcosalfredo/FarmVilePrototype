using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GerenciadorDeFazenda : MonoBehaviour
{
    public Tilemap terrenoTilemap;
    public GameObject plantacaoPrefab; // O Prefab com o script Plantacao.cs
    public SementeSO sementeSelecionada; // Semente para plantar
    // Lista de tiles que NÃO permitem plantio
    public TileBase[] tilesProibidos;
    // Dicionário para rastrear as plantas ativas por posição na célula
    private System.Collections.Generic.Dictionary<Vector3Int, Plantacao> plantasAtivas =
        new System.Collections.Generic.Dictionary<Vector3Int, Plantacao>();

    void Start()
    {
        if (terrenoTilemap == null)
        {
            Debug.LogError("Referência ao Tilemap do Terreno está faltando!");
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // Converte a posição do mouse na tela para a posição do mundo
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            // Converte a posição do mundo para a posição da célula no Tilemap
            Vector3Int cellPos = terrenoTilemap.WorldToCell(mouseWorldPos);

            // Se houver uma planta, tente colher. Se não houver, tente plantar.
            if (plantasAtivas.ContainsKey(cellPos))
            {
                TentarColher(cellPos);
            }
            else
            {
                TentarPlantar(cellPos);
            }
        }
    }

    private void TentarPlantar(Vector3Int cellPos)
    {
        if (sementeSelecionada == null)
        {
            Debug.Log("Selecione uma semente para plantar primeiro!");
            return;
        }

        // 1. Verifica se a célula é válida para plantio (ex: se o Tilemap tem um Tile ali)
        // Por enquanto, qualquer célula é válida.
        TileBase tileNaCelula = terrenoTilemap.GetTile(cellPos);
        if (tileNaCelula == null ||
            (tilesProibidos != null && System.Array.Exists(tilesProibidos, t => t == tileNaCelula)))
        {
            Debug.Log("Célula inválida para plantio.");
            return;
        }

        // 2. Instancia o Prefab da Plantação
        Vector3 worldPos = terrenoTilemap.GetCellCenterWorld(cellPos);
        GameObject novaPlantaGO = Instantiate(plantacaoPrefab, worldPos, Quaternion.identity);

        // 3. Inicializa o script Plantacao
        Plantacao novaPlantacao = novaPlantaGO.GetComponent<Plantacao>();
        if (novaPlantacao != null )
        {
            novaPlantacao.IniciarPlantio(sementeSelecionada);
            plantasAtivas.Add(cellPos, novaPlantacao);
        }
    }

    private void TentarColher(Vector3Int cellPos)
    {
        Plantacao planta = plantasAtivas[cellPos];

        if (planta.EstaProntaParaColheita())
        {
            int valorGanho = planta.Colher();
            plantasAtivas.Remove(cellPos);
        }
        else
        {
            Debug.Log("A planta " + planta.semente.nome + " ainda não está madura. Fase: " + planta.FaseAtual);
        }
    }

    // --- Expansão: Seleção de Sementes ---

    // Método de um botão na UI para mudar a semente ativa
    public void SelecionarSemente(SementeSO semente)
    {
        sementeSelecionada = semente;
        Debug.Log("Semente selecionada: " + semente.nome);
    }
}