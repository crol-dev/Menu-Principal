using UnityEngine;

[CreateAssetMenu(menuName = "TextAdventure/InputActions/Pensar")]
public class Pensar : InputAction
{
    public override void RespondToInput(GameController controller, string[] separatedInputWords)
    {
        controller.LogStringWithReturn(
            "Ele está resistindo. Mas não negando.\n" +
            "A raiva parece uma defesa, não a doença.\n" +
            "Talvez a mente dele esteja gritando há anos… e ninguém ouviu.\n\n" +
            "Há algo ali. Algo profundo. Você pode senti-lo lutando contra memórias que ainda queimam."
        );

        controller.pensou = true;
    }
}