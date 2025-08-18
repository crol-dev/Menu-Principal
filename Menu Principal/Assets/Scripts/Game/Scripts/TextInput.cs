using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextInput : MonoBehaviour
{
    public InputField inputField; // arraste o campo do Inspector aqui
    GameController controller;

    void Awake()
    {
    controller = FindFirstObjectByType<GameController>();
    inputField.onEndEdit.AddListener(AcceptStringInput);
    }

    void AcceptStringInput(string userInput)
    {

        if (string.IsNullOrWhiteSpace(userInput)) return;

        userInput = userInput.ToLower();

        // Mostra o que o jogador digitou no log normalmente
        controller.LogPlayerCommand("> " + userInput);

        char[] delimiterCharacters = { ' ' };
        string[] separatedInputWords = userInput.Split(delimiterCharacters);

        foreach (InputAction inputAction in controller.inputActions)
        {
            if (inputAction.keyWord == separatedInputWords[0])
            {
                inputAction.RespondToInput(controller, separatedInputWords);
                break;
            }
        }

        InputComplete();
    }

    void InputComplete()
    {
        inputField.ActivateInputField(); // coloca o cursor de volta
        inputField.text = ""; // limpa o campo
    }
}
