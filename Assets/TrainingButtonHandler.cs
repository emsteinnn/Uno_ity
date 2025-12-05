using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TrainingButtonHandler : MonoBehaviour
{
    [Header("UI Setup")]
    public Button buildAIButton;
    public List<GameObject> questionOptionGroups; // Parents of the 2 big buttons per question
    public List<Image> answerSlotImages; // Small cards under each question
    public List<Sprite> optionSprites; // Sprites corresponding to each large button

    private HashSet<QuestionID> answeredQuestions = new HashSet<QuestionID>();
    
    void Start()
    {
        // Reset state on scene load
        answeredQuestions.Clear();
        buildAIButton.gameObject.SetActive(false);
        
        // Reset all question groups to be visible
        foreach (var group in questionOptionGroups)
        {
            if (group != null)
                group.SetActive(true);
        }
        
        // Clear answer slot images
        foreach (var slotImage in answerSlotImages)
        {
            if (slotImage != null)
                slotImage.enabled = false;
        }
    }
    public void SetQuestionChoice(int questionID, bool isFirstOption, Image selectedImage)
    {
        var qID = (QuestionID)questionID;

        // Save the player's choice
        var existing = PlayerTrainingData.Instance.choices
            .FindIndex(q => q.id == qID);

        var newOption = new QuestionOption(qID, isFirstOption);

        if (existing >= 0)
            PlayerTrainingData.Instance.choices[existing] = newOption;
        else
            PlayerTrainingData.Instance.choices.Add(newOption);

        // Replace the slot image with the selected button�s image
        answerSlotImages[questionID].sprite = selectedImage.sprite;
        answerSlotImages[questionID].enabled = true;

        // Hide both option buttons for that question
        questionOptionGroups[questionID].SetActive(false);

        // Track answered questions
        answeredQuestions.Add(qID);
        CheckAllQuestionsAnswered();
    }
    public void OnLeftButton(int questionID)
    {
        Image selectedImage = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<Image>();
        SetQuestionChoice(questionID, true, selectedImage);
    }

    public void OnRightButton(int questionID)
    {
        Image selectedImage = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<Image>();
        SetQuestionChoice(questionID, false, selectedImage);
    }
    private void CheckAllQuestionsAnswered()
    {
        if (answeredQuestions.Count >= 3)
        {
            buildAIButton.gameObject.SetActive(true);
        }
    }

    public void saveTraining()
    {
        TrainingSaver.Save();
        
        // Mark tutorial as completed since they built their AI
        PlayerPrefs.SetInt("TutorialCompleted", 1);
        PlayerPrefs.Save();
        Debug.Log("Tutorial marked as completed - player built their AI");
        
        SceneManager.LoadScene("Game");
    }
}
