
using UnityEngine;
using TMPro;

public class NPCDialogue : MonoBehaviour
{
    public string dialogue;
    public TMP_Text dialogueText;

    void Start()
    {
        dialogueText.gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            dialogueText.text = dialogue;
            dialogueText.gameObject.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            dialogueText.gameObject.SetActive(false);
        }
    }
}
