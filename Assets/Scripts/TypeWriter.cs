using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TypeWriter : MonoBehaviour
{
    public TMP_Text textComponent; // A szövegmezõ, amiben megjelenik az írás
    public Button nextButton;  // A gomb, amit letiltunk az írás közben
    public float typeSpeed = 0.05f; // Az írás sebessége (mp betûnként)
    public string startText;

    private void Start()
    {
        // Teszt szöveg automatikus elindítás
        StartTypeWriter(startText);
    }

    public void StartTypeWriter(string textMessage)
    {
        StopAllCoroutines(); // Ha éppen fut egy írás, állítsuk meg
        StartCoroutine(TypeWriterEffect(textMessage));
    }

    private IEnumerator TypeWriterEffect(string textMessage)
    {
        if (nextButton != null)
            nextButton.interactable = false; // Gomb inaktiválása

        textComponent.text = ""; // Töröljük a szövegmezõt
        foreach (char letter in textMessage.ToCharArray())
        {
            textComponent.text += letter; // Betû hozzáadása
            yield return new WaitForSeconds(typeSpeed); // Várakozás a következõ betûre
        }

        if (nextButton != null)
            nextButton.interactable = true; // Gomb újra aktiválása
    }
}