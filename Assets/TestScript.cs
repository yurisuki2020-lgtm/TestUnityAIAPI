using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class PoeNpcDialogue : MonoBehaviour
{
    [Header("Poe API Settings")]
    [SerializeField] private string apiKey = "sk-poe-ZVZ4uJiRueCrKsJYUuhPaaUVAX55ejCfgnfg4tSpRNQ";
    [SerializeField] private string model = "gpt-4o-mini";
    [SerializeField] private string endpoint = "https://api.poe.com/v1/responses";

    [Header("UI")]
    [SerializeField] private TMP_Text npcText;

    [Header("NPC Prompt")]
    [TextArea(5, 10)]
    [SerializeField]
    private string prompt =
        "You are a friendly village shopkeeper NPC in a fantasy RPG. " +
        "Speak in 2 or 3 short sentences. Welcome the player and mention that you sell potions.";

    [System.Serializable]
    private class PoeRequest
    {
        public string model;
        public string input;
    }

    [System.Serializable]
    private class PoeResponse
    {
        public string output_text;
    }

    public void GenerateNpcText()
    {
        StartCoroutine(SendRequestToPoe());
    }

    private IEnumerator SendRequestToPoe()
    {
        if (npcText != null)
            npcText.text = "NPC is thinking...";

        PoeRequest requestData = new PoeRequest
        {
            model = model,
            input = prompt
        };

        string jsonBody = JsonUtility.ToJson(requestData);

        using (UnityWebRequest request = new UnityWebRequest(endpoint, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();

            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", "Bearer " + apiKey);

            yield return request.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
            bool hasError = request.result == UnityWebRequest.Result.ConnectionError ||
                            request.result == UnityWebRequest.Result.ProtocolError;
#else
            bool hasError = request.isNetworkError || request.isHttpError;
#endif

            if (hasError)
            {
                Debug.LogError("Poe API Error: " + request.error);
                Debug.LogError("Response body: " + request.downloadHandler.text);

                if (npcText != null)
                    npcText.text = "Error: " + request.error;

                yield break;
            }

            string responseJson = request.downloadHandler.text;
            Debug.Log("Poe response: " + responseJson);

            PoeResponse responseData = JsonUtility.FromJson<PoeResponse>(responseJson);

            if (responseData != null && !string.IsNullOrEmpty(responseData.output_text))
            {
                if (npcText != null)
                    npcText.text = responseData.output_text;
            }
            else
            {
                if (npcText != null)
                    npcText.text = "No output_text found in response.";

                Debug.LogWarning("Could not read output_text from response.");
            }
        }
    }
}
