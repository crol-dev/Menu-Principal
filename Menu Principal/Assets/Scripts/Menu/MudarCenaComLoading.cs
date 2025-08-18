using UnityEngine;
using UnityEngine.SceneManagement;

public class MudarCenaComLoading : MonoBehaviour
{
    void Start()
    {
        Debug.Log("Script ativo!");
    }
    public void IrParaProject()
    {
        if (Application.CanStreamedLevelBeLoaded("Loading"))
        {
            PlayerPrefs.SetString("CenaParaCarregar", "Project");
            SceneManager.LoadScene("Loading");
        }
        else
        {
            Debug.LogError("A cena 'Loading' não foi encontrada! Verifique se ela está na Build Settings.");
        }
}
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Você saiu!");
    }    
}



