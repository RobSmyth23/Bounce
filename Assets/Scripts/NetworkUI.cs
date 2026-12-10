using UnityEngine;
using Unity.Netcode;


// This script was developed with AI assistance from ChatGPT. The code used here was discussed and final changes were completed by me. Suggestions from
// ChatGPT were reviewed and analysed before considering using the code/parts of the codes in the script.

public class NetworkUI : MonoBehaviour
{
    //add on screen buttons to start a host session that a client can join
    private void OnGUI()
    {
        if (NetworkManager.Singleton == null)
            return;

        if (!NetworkManager.Singleton.IsListening)
        {
            if (GUI.Button(new Rect(10, 10, 150, 40), "Start Host"))
                NetworkManager.Singleton.StartHost();

            if (GUI.Button(new Rect(10, 60, 150, 40), "Start Client"))
                NetworkManager.Singleton.StartClient();
        }
    }
}