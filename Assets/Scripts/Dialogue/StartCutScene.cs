using UnityEngine;

/// <summary>
/// Will place the player into the CutScene Scene and play a specific dialogue
/// </summary>
public class StartCutScene : MonoBehaviour
{
    [Tooltip("Put name of conversation to start CutScene")]
    public string cutSceneName;

    private string CutScene_Scene = "CutScenes";

    /// <summary>
    /// Send the player to CutScenes and start corresponding conversation
    /// </summary>
    public void BeginCutScene(string _cutScene)
    {
        string conversationToStart = !string.IsNullOrWhiteSpace(cutSceneName) ? cutSceneName : _cutScene;

        if (string.IsNullOrWhiteSpace(conversationToStart))
        {
            Debug.LogWarning("StartCutScene: No cutscene conversation name was provided.", this);
            return;
        }

        // Save the conversation name before changing scenes
        CutsceneLaunchData.SetConversation(conversationToStart);

        LoadingScreen.LoadScene(CutScene_Scene);
    }
}