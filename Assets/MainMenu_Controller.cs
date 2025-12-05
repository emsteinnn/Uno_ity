using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MainMenu_Controller : MonoBehaviour
{
    [SerializeField] private GameObject[] menus;
    [SerializeField] private GameObject tutorialCanvas;
    [SerializeField] private GameObject gameCanvas;
    public int currentMenu;

    // Start is called before the first frame update
    void Start()
    {
        currentMenu = 0;
        Debug.Log("=== MainMenu_Controller Started Successfully! ===");
        Debug.Log($"This GameObject name: {gameObject.name}");
        
        // Music is now handled automatically by AudioManager based on scene name
        
        // StartCoroutine(LoadYourAsyncScene());
        // Ensure only the first menu is active
        for (int i = 0; i < menus.Length; i++)
        {
            menus[i].SetActive(i == currentMenu);
        }
    }

    public void goToMenu(int menuNum)
    {
        if (menuNum >= 0 && menuNum < menus.Length)
        {
            menus[currentMenu].SetActive(false);
            menus[menuNum].SetActive(true);
            currentMenu = menuNum;
        }
        else
        {
            Debug.LogError("Invalid menu index: " + menuNum);
        }
    }

    public void previousMenu()
    {
        if (currentMenu > 0)
        {
            menus[currentMenu].SetActive(false);
            menus[--currentMenu].SetActive(true);
        }
    }

    public void quitGame()
    {
        Debug.Log("QUIT GAME BUTTON CLICKED!");
        
        #if UNITY_EDITOR
            Debug.Log("Quitting in Editor (will stop play mode)");
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Debug.Log("Quitting Application");
            Application.Quit();
        #endif
    }

    public void startGame()
    {
        // Ensure the next scene index is within range
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.LogError("No scene exists at index: " + nextSceneIndex);
        }
    }


    public void SwitchToGameCanvas()
    {
        if (tutorialCanvas != null)
            tutorialCanvas.SetActive(false);

        if (gameCanvas != null)
            gameCanvas.SetActive(true);
        else
            Debug.LogWarning("Game canvas reference is missing!");
    }
    IEnumerator LoadYourAsyncScene()
    {
        // The Application loads the Scene in the background as the current Scene runs.
        // This is particularly good for creating loading screens.
        // You could also load the Scene by using sceneBuildIndex. In this case Scene2 has
        // a sceneBuildIndex of 1 as shown in Build Settings.

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(1);

        // Wait until the asynchronous scene fully loads
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }


}
