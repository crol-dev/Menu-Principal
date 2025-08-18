using UnityEngine;

[CreateAssetMenu(menuName = "TextAdventure/InputActions/Diario")]
public class Diario : InputAction
{
    public override void RespondToInput(GameController controller, string[] separatedInputWords)
    {

        string texto =
            "*Diagnóstico Psicológico – João Alberto*\n\n" +
            "*Paciente:* João Alberto\n" +
            "*Idade:* 68 anos\n" +
            "*Encaminhado por:* Filha\n\n" +
            "*Estado emocional na chegada:*\n" +
            "Instável, defensivo, introspectivo.\n" +
            "Postura retraída, fala contida. Apresenta resistência ao processo terapêutico, porém não nega a necessidade de ajuda.\n\n" +
            "*Histórico imediato:*\n" +
            "A filha do paciente relatou episódios recentes de agressividade, surtos de raiva e comportamento destrutivo.\n" +
            "João se recusa a admitir problemas emocionais, utilizando a negação como defesa primária.\n" +
            "No entanto, a linguagem corporal, a fala hesitante e o olhar disperso revelam um homem à beira do colapso emocional.";

        controller.LogStringWithReturn("DIÁRIO DA HELENA\n" + texto + controller.diarioTexto);


    }
}