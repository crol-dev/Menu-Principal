using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [HideInInspector] public string diarioTexto = "";
    [HideInInspector] public bool textoRevelado = true;
    public float typingSpeed = 0.02f;
    Coroutine revealCoroutine;
    [HideInInspector] public bool observou;
    [HideInInspector] public bool pensou;
    [HideInInspector] public bool conversou;

    public Text displayText;
    public InputAction[] inputActions;

    [HideInInspector] public RoomNavigation roomNavigation;
    [HideInInspector] public List<string> interactionDescriptionsInRoom = new List<string>();

    List<string> actionLog = new List<string>();


    // Use this for initialization
    void Awake()
    {
        roomNavigation = GetComponent<RoomNavigation>();
    }

    void Start()
    {
        DisplayRoomText();
    }

    public void DisplayLoggedText()
    {
        string logAsText = string.Join("\n", actionLog.ToArray());

        displayText.text = logAsText;
    }

    public void DisplayRoomText()
    {
        ClearCollectionsForNewRoom();

        UnpackRoom();

        string joinedInteractionDescriptions = string.Join("\n", interactionDescriptionsInRoom.ToArray());

        string combinedText = roomNavigation.currentRoom.description + "\n" + joinedInteractionDescriptions;

        LogStringWithReturn(combinedText);

        AtualizarDiario(); // chama a função para adicionar novas entradas no diário
    }

    void UnpackRoom()
    {
        roomNavigation.UnpackExitsInRoom();
    }

    void ClearCollectionsForNewRoom()
    {
        interactionDescriptionsInRoom.Clear();
        roomNavigation.ClearExits();
    }

    string lastNarrative = "";

    public void LogStringWithReturn(string stringToAdd)
    {
        // Evita repetir a narrativa da sala ou descrição, mas ainda aceita comandos do jogador
        if (stringToAdd == lastNarrative && !stringToAdd.StartsWith(">"))
            return;

        if (!stringToAdd.StartsWith(">"))
            lastNarrative = stringToAdd;

        actionLog.Add(stringToAdd + "\n");

        if (revealCoroutine != null)
            StopCoroutine(revealCoroutine);

        revealCoroutine = StartCoroutine(RevealText(stringToAdd + "\n"));
    }

    private IEnumerator RevealText(string fullText)
    {
        textoRevelado = false; // começou a revelar
        displayText.text = "";

        foreach (char c in fullText)
        {
            displayText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        textoRevelado = true; // terminou
    }

    public void LogPlayerCommand(string command)
    {
        actionLog.Add(command + "\n");
        displayText.text = string.Join("\n", actionLog.ToArray());
    }

    internal void LogStringWithReturn(object value)
    {
        throw new NotImplementedException();
    }

    private HashSet<string> salasVisitadas = new HashSet<string>(); // evita repetição

    void AtualizarDiario()
    {
        Debug.Log("Atualizando o Diario...");

        string nomeSala = roomNavigation.currentRoom.name.ToLower();
        Debug.Log("Sala atual: " + nomeSala);

        if (salasVisitadas.Contains(nomeSala)) return;
        salasVisitadas.Add(nomeSala);

        string entrada = "";

        switch (nomeSala)
        {
            case "kitchen":
                entrada = "*Entrada: Cozinha*\nO ambiente traz cheiro de ferro, calor opressor, e um copo quebrado em 9 cacos. Uma lembrança se manifesta:\nJoão, ainda criança, sofre violência física por parte do pai, enquanto a mãe, em vez de protegê-lo, o culpa.\n'Ela disse que a culpa era minha por ter quebrado o copo...'\nEsse momento cristalizou uma culpa injusta.\nO copo é símbolo da infância partida — e o número 9 representa a fratura emocional.\n\n\n";
                break;

            case "livingroom":
                entrada = "*Entrada: Sala*\nO silêncio ecoa. As poltronas estão voltadas para a parede, como se ignorassem o mundo. Há uma moldura caída no chão (09/12/1945)...\n\n\n";
                break;

            case "sisterbedroom":
                entrada = "*Entrada: Quarto da Irmã*\nO cômodo carrega memórias densas. Um cheiro de mofo e nostalgia paira no ar...\n\n\n";
                break;

            case "hallway":
                entrada = "*Entrada: Corredor*\nParedes estreitas, marcas nas quinas. Parece um local de passagem ignorado, mas essencial...\n\n\n";
                break;

            case "joaobedroom":
                entrada = "*Entrada: Quarto do João*\nO inconsciente bloqueia uma última porta com um cadeado numérico...\n\n\n";
                break;
        }

    if (!string.IsNullOrEmpty(entrada))
    {
        diarioTexto += "\n\n" + entrada;
        Debug.Log("Nova entrada adicionada ao diário.");
    }
}


}
