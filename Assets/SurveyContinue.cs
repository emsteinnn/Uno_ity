using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class SurveyContinue : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_InputField firstNameField;
    [SerializeField] private TMP_InputField lastInitialField;
    [SerializeField] private TMP_Dropdown gradeDropdown;
    [SerializeField] private TMP_Text alertText;
    [SerializeField] private MainMenu_Controller controller;

    [System.Serializable]
    public class StudentData
    {
        public string firstName;
        public string lastInitial;
        public string grade;
    }

    public void OnContinueClicked()
    {
        string firstName = firstNameField.text.Trim();
        string lastInitial = lastInitialField.text.Trim();
        string grade = gradeDropdown.options[gradeDropdown.value].text;

        if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastInitial) || string.IsNullOrEmpty(grade))
        {
            alertText.text = "Please fill all fields before continuing!";
            return;
        }

        // Combine first name and last initial for full name
        string fullName = $"{firstName} {lastInitial}";

        // Save to PlayerPrefs so GameController can access it
        PlayerPrefs.SetString("PlayerName", fullName);
        PlayerPrefs.SetString("PlayerGrade", grade);
        PlayerPrefs.SetString("PlayerFirstName", firstName);
        PlayerPrefs.SetString("PlayerLastInitial", lastInitial);
        PlayerPrefs.Save();

        Debug.Log($"Player data saved to PlayerPrefs: {fullName}, Grade: {grade}");

        // Also save to JSON file (optional backup)
        StudentData data = new StudentData
        {
            firstName = firstName,
            lastInitial = lastInitial,
            grade = grade
        };

        string fileName = $"{firstName}_{lastInitial}_Data.json";
        string filePath = Path.Combine(Application.persistentDataPath, fileName);
        File.WriteAllText(filePath, JsonUtility.ToJson(data, true));

        Debug.Log($"Backup data saved to: {filePath}");

        controller.goToMenu(2);
    }
}
