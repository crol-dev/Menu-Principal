using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TextReveal : MonoBehaviour
{
    [SerializeField] private float interval = 0.2f;
    [SerializeField] private Text text; // Agora usando UI.Text padrão

    private void Awake()
    {
        if (text == null)
            text = GetComponent<Text>(); // Tenta pegar automaticamente
    }

    private void Start() => StartCoroutine(RevealChars());

    private IEnumerator RevealChars()
    {
        var charCount = text.text.Length;

        string fullText = text.text;
        text.text = "";

        for (int i = 0; i <= charCount; i++)
        {
            text.text = fullText.Substring(0, i);
            yield return new WaitForSeconds(interval);
        }
    }
}
