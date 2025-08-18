using UnityEngine;

[CreateAssetMenu(menuName = "TextAdventure/InputActions/Observar")]
public class Observar : InputAction
{
    public override void RespondToInput(GameController controller, string[] separatedInputWords)
    {
        controller.LogStringWithReturn(
            "Você sabe seu nome. Releu a ficha dele durante toda a madrugada.\n\n" +
            "João Alberto, 68 anos. Viúvo. Aposentado.\n" +
            "A filha relatou episódios recentes de gritos, objetos quebrados e vizinhos assustados.\n" +
            "Nunca aceitou terapia. Mas desta vez, ela insistiu.\n\n" +
            "João está tenso. Os punhos estão marcados de calos e cicatrizes antigas.\n" +
            "O rosto carrega linhas duras — mas os olhos... os olhos tremem.\n" +
            "Ele veste uma camisa social desbotada, abotoada até o colarinho.\n" +
            "A respiração é curta. Há um incômodo nele, como se quisesse fugir da própria pele."
        );

        controller.observou = true;
    }
}