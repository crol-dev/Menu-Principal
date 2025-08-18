using UnityEngine;

[CreateAssetMenu(menuName = "TextAdventure/InputActions/Conversar")]
public class Conversar : InputAction
{
    public override void RespondToInput(GameController controller, string[] separatedInputWords)
    {
        controller.LogStringWithReturn(
            "Você limpa a garganta.\n\n" +
            "— Boa tarde, João. Fico feliz que tenha vindo.\n\n" +
            "Ele não responde de imediato. Move apenas os olhos na sua direção.\n\n" +
            "— Foi minha filha quem quis. Disse que se eu não viesse, ia chamar a polícia da próxima vez.\n\n" +
            "— E o senhor, o que sente sobre isso?\n\n" +
            "Ele suspira.\n\n" +
            "— Sinto que todo mundo acha que eu tô doente. Mas ninguém pergunta por quê."
        );

        controller.conversou = true;
    }
}