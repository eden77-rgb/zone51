using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // OBLIGATOIRE si tu utilises TextMeshPro pour ton texte UI

public class Door2_Collider : MonoBehaviour
{
    [Header("UI Element")]
    // Glisse ton texte UI ici dans l'inspecteur
    public TextMeshProUGUI promptText;

    private bool isInside = false;

    void Start()
    {
        // On s'assure que le texte est caché au début du jeu
        if (promptText != null)
        {
            promptText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        // Si le joueur est dans la zone ET qu'il appuie sur E
        if (isInside && Input.GetKeyDown(KeyCode.E))
        {
            SceneManager.LoadScene("inside");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isInside = true;

            if (promptText != null)
            {
                promptText.text = "E to enter";
                promptText.gameObject.SetActive(true); // On affiche le texte
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Quand le joueur s'éloigne de la porte
        if (other.CompareTag("Player"))
        {
            isInside = false;

            if (promptText != null)
            {
                promptText.gameObject.SetActive(false); // On cache le texte
            }
        }
    }
}