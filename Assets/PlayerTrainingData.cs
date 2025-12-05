using System.Collections.Generic;
using UnityEngine;

public class PlayerTrainingData : MonoBehaviour
{
    public static PlayerTrainingData Instance;

    public List<QuestionOption> choices = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this); // survive scene changes
        }
    }
}
