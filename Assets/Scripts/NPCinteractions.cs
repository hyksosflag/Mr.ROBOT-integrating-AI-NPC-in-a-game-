using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using StarterAssets;
using UnityEngine.Networking;
using System.Collections;
using System.Text;

public class NPCInteractions : MonoBehaviour
{
    public GameObject interactText;
    public GameObject dialoguePanel;

    private string apiUrl = "http://localhost:5001/v1/chat/completions";

    public TMP_InputField playerInputField;
    public TMP_Text npcResponseText;

    public ThirdPersonController playerMovement;

    private bool playerNearby = false;
    private bool dialogueOpen = false;

    [System.Serializable]
    private class Message
    {
        public string role;
        public string content;
    }

    [System.Serializable]
    private class GroqRequest
    {
        public string model;
        public Message[] messages;
        public int max_tokens;
    }

    [System.Serializable]
    private class GroqMessage
    {
        public string role;
        public string content;
    }

    [System.Serializable]
    private class Choice
    {
        public GroqMessage message;
    }

    [System.Serializable]
    private class GroqResponce
    {
        public Choice[] choices;
    }

    private void Start()
    {
        interactText.SetActive(false);
        dialoguePanel.SetActive(false);

        if (npcResponseText != null)
            npcResponseText.text = "Bonjour, je suis un NPC, je peux répondre à vos questions.";
    }

    private void Update()
    {
        if (playerNearby && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame && !dialogueOpen)
        {
            dialoguePanel.SetActive(true);
            interactText.SetActive(false);
            dialogueOpen = true;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (playerMovement != null)
            playerMovement.enabled = false;
        }

        if (dialogueOpen && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseDialogue();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;

            if (!dialogueOpen)
                interactText.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            interactText.SetActive(false);
            dialoguePanel.SetActive(false);
            dialogueOpen = false;
        }
    }

    public void SendMessageToNPC()
    {
        if (playerInputField == null || npcResponseText == null)
            return;

        string playerMessage = playerInputField.text.ToLower().Trim();

        if (playerMessage == "")
        {
            npcResponseText.text = "Écris quelque chose.";
            return;
        }
        npcResponseText.text = "Envoi en cours...";
        Debug.Log("SendMessageToNPC appelée avec : " + playerMessage);
        StartCoroutine(SendToGroq(playerMessage));

        playerInputField.text = "";
        playerInputField.ActivateInputField();
    }

    public void CloseDialogue()
    {
        dialoguePanel.SetActive(false);

        if (playerNearby)
            interactText.SetActive(true);

        dialogueOpen = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (playerMovement != null)
        playerMovement.enabled = true;
    }
    private IEnumerator SendToGroq(string playerMessage)
    {
        GroqRequest requestData = new GroqRequest
        {
            model = "local-model",
            messages = new Message[]
            {
                new Message { role = "system", content = "Tu es un NPC. Réponds brièvement en français." },
                new Message { role = "user", content = playerMessage },
            },
            max_tokens = 40
        };


        string jsonBody = JsonUtility.ToJson(requestData);

        UnityWebRequest request = new UnityWebRequest(apiUrl, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);

        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string jsonResponse = request.downloadHandler.text;
            Debug.Log(jsonResponse);

            GroqResponce responseData = JsonUtility.FromJson<GroqResponce>(jsonResponse);

            if (responseData != null &&
                responseData.choices != null &&
                responseData.choices.Length > 0 &&
                responseData.choices[0].message != null)
            {
                npcResponseText.text = responseData.choices[0].message.content;
            }
            else
            {
                npcResponseText.text = "probléme de format.";
            }
        }
        else
        {
            Debug.LogError("Erreur API : " + request.error);
            Debug.LogError(request.downloadHandler.text);
            npcResponseText.text = "Erreur API : " + request.error;
        }
    }
}