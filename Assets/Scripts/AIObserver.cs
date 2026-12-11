using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using System.Text;
using System.IO;
using System;
using TMPro;


/*
 * AI Assistance Acknowledgement:
 * ChatGPT was used to assist with developing the Unity-to-Ollama API request structure, screenshot encoding and JSON response handling. 
 * I adapted, tested and integrated this code into my project, added the model and its settings, and API connection, and
 * tested and modified the implementation to work with my project.
 */


public class AIObserver : MonoBehaviour
{
    // Settings for connecting to Ollama
    public string ollamaURL = "http://localhost:11434/api/generate";
    public string modelName = "qwen2.5vl:3b";

    // How often the game takes a screenshot
    public float captureInterval = 10f;

    // Text that displays what the AI says
    public TMP_Text dialogueText;

    private bool isProcessing = false;

    void Start()
    {
        StartCoroutine(CaptureLoop());
    }

    // Keeps taking screenshots at the set interval
    IEnumerator CaptureLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(captureInterval);

            if (!isProcessing)
            {
                yield return SendScreenshot();
            }
        }
    }

    // Takes a screenshot, saves it and sends it to the AI
    IEnumerator SendScreenshot()
    {
        isProcessing = true;

        yield return new WaitForEndOfFrame();

        string imagePath = Application.temporaryCachePath + "/AIObservation.png";

        // Save the current game screen as an image
        ScreenCapture.CaptureScreenshot(imagePath);

        // Wait until Unity has finished saving the screenshot
        yield return new WaitForSeconds(2f);

        if (!File.Exists(imagePath))
        {
            Debug.LogWarning("Screenshot could not be found.");
            isProcessing = false;
            yield break;
        }

        // Load the saved image
        byte[] imageBytes = File.ReadAllBytes(imagePath);

        string image = Convert.ToBase64String(imageBytes);

        string prompt = "You are an NPC in a game. Describe what you see in this screenshot as if you were the NPC talking to the player. " +
                        "Briefly describe the player, their appearance and what appears to be happening around them. " +
                        "Keep it natural and concise, using 1–2 sentences.";

        // Build the message for Ollama
        OllamaRequest message = new OllamaRequest();
        message.model = modelName;
        message.prompt = prompt;
        message.images = new string[] { image };
        message.stream = false;

        string json = JsonUtility.ToJson(message);


        // AI assistance: ChatGPT helped provide the initial HTTP POST
        // request structure for communicating with the Ollama API.
        // I adapted the request to send my game screenshots.

        // Send the screenshot to Ollama
        using (UnityWebRequest request = new UnityWebRequest(ollamaURL, "POST"))
        {
            byte[] body = Encoding.UTF8.GetBytes(json);

            request.uploadHandler = new UploadHandlerRaw(body);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.timeout = 300;

            Debug.Log("Sending screenshot to AI...");

            float startTime = Time.realtimeSinceStartup;

            yield return request.SendWebRequest();

            float responseTime = Time.realtimeSinceStartup - startTime;

            if (request.result == UnityWebRequest.Result.Success)
            {
                OllamaResponse reply = JsonUtility.FromJson<OllamaResponse>(
                    request.downloadHandler.text);

                Debug.Log("AI says: " + reply.response);
                Debug.Log("AI response time: " + responseTime.ToString("F1") + " seconds");

                if (dialogueText != null)
                {
                    dialogueText.text = reply.response;
                }
            }
            else
            {
                Debug.LogWarning("AI request failed: " + request.error);
            }
        }

        // Delete the temporary screenshot after sending it to save memory
        if (File.Exists(imagePath))
        {
            File.Delete(imagePath);
        }

        isProcessing = false;
    }



    // AI assistance: ChatGPT helped with the JSON data structure
    // required to send the image, model name and prompt to Ollama,
    // and to process the response returned by the AI.

    // Storing the information sent to and received from Ollama
    [System.Serializable]
    public class OllamaRequest
    {
        public string model;
        public string prompt;
        public string[] images;
        public bool stream;
    }

    [System.Serializable]
    public class OllamaResponse
    {
        public string response;
    }
}
