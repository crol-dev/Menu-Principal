using UnityEngine;
using UnityEngine.SceneManagement;

public class DontDestroyThis : MonoBehaviour
{
    public string sceneToDestroyIn = "Project"; // Nome da cena onde o som será destruído

    void Start()
    {
        DontDestroyOnLoad(gameObject);

        // Escuta quando a cena muda
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == sceneToDestroyIn)
        {
            Destroy(gameObject); // Destroi o objeto com som
        }
    }

    void OnDestroy()
    {
        // Remove o listener para evitar erros ao destruir
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}