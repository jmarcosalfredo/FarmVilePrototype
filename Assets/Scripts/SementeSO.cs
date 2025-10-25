using UnityEngine;

[CreateAssetMenu(fileName = "NovaSemente", menuName = "Fazenda/Semente")]
public class SementeSO : ScriptableObject
{
    [Header("Identificação")]
    public string nome;
    public int id;

    [Header("Fases de Crescimento")]
    // Array de Sprites que representam as fases de crescimento da planta.
    // O último Sprite será o da colheita.
    public Sprite[] fasesCrescimento;

    [Header("Tempo")]
    // Tempo em segundos que leva para a planta avançar para a próxima fase.
    public float tempoPorFase = 5f;

    [Header("Economia")]
    public int precoSemente = 10;
    public int valorColheita = 50;
}