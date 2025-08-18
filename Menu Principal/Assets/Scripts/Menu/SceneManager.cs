using System.Collections;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GerenciaCena : MonoBehaviour
{
    public string Nome;
    public void MudaCena(string NomeCena)
    {
        Nome = NomeCena;
        StartCoroutine("Abrir");
    }

    private IEnumerator Abrir()
    {
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(Nome);

    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Você saiu!");
    }
}