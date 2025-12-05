using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Simple quit button script - attach directly to quit button
/// </summary>
[RequireComponent(typeof(Button))]
public class QuitButton : MonoBehaviour
{
    void Start()
    {
        Button btn = GetComponent<Button>();
        btn.onClick.AddListener(QuitGame);
        Debug.Log("QuitButton script attached and ready!");
    }

    public void QuitGame()
    {
        Debug.Log("=== QUIT BUTTON CLICKED! ===");
        
        #if UNITY_EDITOR
            Debug.Log("Stopping Play Mode (Editor)");
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Debug.Log("Quitting Application (Build)");
            Application.Quit();
        #endif
    }
}
