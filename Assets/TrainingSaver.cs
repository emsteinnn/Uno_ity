using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class TrainingSaver
{
    private static string path => Application.persistentDataPath + "/training.json";

    public static void Save()
    {
        var json = JsonUtility.ToJson(new SerializableChoices(PlayerTrainingData.Instance.choices));
        File.WriteAllText(path, json);
        Debug.Log("Saved training data to: " + path);
    }

    public static List<QuestionOption> Load()
    {
        if (!File.Exists(path))
        {
            Debug.LogWarning("Training data not found!");
            return new List<QuestionOption>();
        }

        var json = File.ReadAllText(path);
        var wrapper = JsonUtility.FromJson<SerializableChoices>(json);
        return wrapper.ToList();
    }

    // Workaround for Unity's limited JSON support
    [System.Serializable]
    private class SerializableChoices
    {
        public List<QuestionID> ids = new();
        public List<bool> prefs = new();

        public SerializableChoices(List<QuestionOption> options)
        {
            foreach (var opt in options)
            {
                ids.Add(opt.id);
                prefs.Add(opt.preferFirstOption);
            }
        }

        public List<QuestionOption> ToList()
        {
            var result = new List<QuestionOption>();
            for (int i = 0; i < ids.Count; i++)
                result.Add(new QuestionOption(ids[i], prefs[i]));
            return result;
        }
    }
}
