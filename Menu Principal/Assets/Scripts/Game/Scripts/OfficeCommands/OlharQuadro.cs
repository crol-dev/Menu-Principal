using UnityEngine;

[CreateAssetMenu(menuName = "TextAdventure/InputActions/OlharQuadro")]
public class OlharQuadro : InputAction
{
    public override void RespondToInput(GameController controller, string[] separatedInputWords)
    {
        controller.LogStringWithReturn(
            "Você caminha em direção ao quadro, o chão é sujo, empoeirado.\n\n" +
            "O cheiro é de mofo e está abafado. Há uma sensação ruim ao ver o quadro. Você não consegue descrevê-la, pode apenas analisar o quadro:\n\n" +
            "O pai, em pé, rígido como uma estátua.\n" +
            "A mãe, com o rosto virado, expressão entre o cansaço e a fúria contida.\n" +
            "A irmã, escondida atrás dos ombros do pai, com um olhar murcho.\n" +
            "E João... olhos baixos, corpo curvado.\n\n" +
            "No fundo… esta mesma casa. Ela não está com o aspecto esquisito da qual eu olhei. Mas não deixa de ser imponente.\n" +
            "Abaixo, a data: 09/12/1945.\n\n" +
            "Você sente um arrepio.\n\n" +
            "[Diálogo – “Sua família?”]\n — Lembro como se fosse ontem... meu pai, empolgado com o fim da guerra, quis tirar essa foto. Foi caro, mas, segundo ele, marcaria uma nova fase em nossas vidas.\n\n" +
            "Avançar para o corredor?"
        );

    }
} 
