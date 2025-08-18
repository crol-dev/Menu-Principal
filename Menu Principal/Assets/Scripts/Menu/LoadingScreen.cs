using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class LoadingScreen : MonoBehaviour
{
    public Slider barraProgresso;
    public TextMeshProUGUI textoProgresso;
    public AudioSource somDeLoading;

    void Start()
    {
        string cenaParaCarregar = PlayerPrefs.GetString("CenaParaCarregar", "Project");

        if (somDeLoading != null)
            somDeLoading.Play();

        StartCoroutine(CarregarCenaAsync(cenaParaCarregar));
    }

     IEnumerator CarregarCenaAsync(string cenaParaCarregar) // <-- aqui está o parâmetro
    {
        AsyncOperation operacao = SceneManager.LoadSceneAsync(cenaParaCarregar);
        operacao.allowSceneActivation = false;

        float progresso;
        float tempoDeCarregamento = 0f;
        float tempoMinimo = 2f;

        while (!operacao.isDone)
        {
            progresso = Mathf.Clamp01(operacao.progress / 0.9f);
            tempoDeCarregamento += Time.deltaTime;

            if (barraProgresso != null)
                barraProgresso.value = progresso;

            if (textoProgresso != null)
                textoProgresso.text = "Carregando... " + Mathf.RoundToInt(progresso * 100f) + "%";

            if (operacao.progress >= 0.9f && tempoDeCarregamento >= tempoMinimo)
            {
                yield return new WaitForSeconds(0.5f);
                operacao.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
