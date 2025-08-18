using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

[CreateAssetMenu(menuName = "TextAdventure/InputActions/Mergulhar")]
public class Mergulhar : InputAction
{
    public override void RespondToInput(GameController controller, string[] separatedInputWords)
    {
        if (controller.observou && controller.pensou && controller.conversou)
        {
            controller.StartCoroutine(MostrarTextoEMudarCena(controller));
        }
        else
        {
            controller.LogStringWithReturn("Você ainda não está pronta para mergulhar. Tente *observar*, *pensar* e *conversar* primeiro.");
        }
    }

    private IEnumerator MostrarTextoEMudarCena(GameController controller)
    {
        string texto = "*Você inspira fundo...*\n" +
            "Seu corpo começa a ficar mais leve. Um zumbido preenche a sala.\n" +
            "As luzes não se apagam — o mundo ao seu redor se dissolve.\n" +
            "Você mergulha na mente de João Alberto.\n\n" +
            "*Bem-vinda à casa da memória.*";

        controller.LogStringWithReturn(texto);

        // Espera até a digitação terminar
        yield return new WaitUntil(() => controller.textoRevelado);

        // Aguarda mais 1s pra efeito dramático
        yield return new WaitForSeconds(1f);

        SceneManager.LoadScene("Mind");
    }
}