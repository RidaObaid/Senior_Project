using UnityEngine;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// This script populates the Progression Screen with data from the MainGameManager singleton.
/// </summary>
public class ProgressionScreen : MonoBehaviour
{
    [Header("Level UI Fields")]
    [SerializeField] TextMeshProUGUI lvlCompletedTxt;
    [SerializeField] Transform scrollContent;
    [SerializeField] TextMeshProUGUI lvlScorePrefab;

    [Header("Quiz UI Fields")]
    [SerializeField] TextMeshProUGUI quizCompletedTxt;
    [SerializeField] TextMeshProUGUI avgScoreTxt;
    [SerializeField] TextMeshProUGUI codeQuizScore;
    [SerializeField] TextMeshProUGUI networkQuizScore;
    [SerializeField] TextMeshProUGUI databaseQuizScore;

    [Header("Grade UI Fields")]
    [SerializeField] TextMeshProUGUI codeGradeTxt;
    [SerializeField] TextMeshProUGUI networkGradeTxt;
    [SerializeField] TextMeshProUGUI databaseGradeTxt;

    Progression progression;

    private void Start()
    {
        progression = GetComponent<Progression>();
        PopulateStats();
    }

    void PopulateStats()
    {
        if (progression == null || !progression.IsAvailable())
        {
            Debug.LogError("Progression, LevelManager, or QuizManager not found! Cannot load stats. Make sure you started your game from a scene that has the MainGameManager.");
            return;
        }
        Debug.Log("Progression found. Will start displaying information.");
        // Display Level Scores
        if (progression.CanDisplayLevel())
            DisplayLevels();
        else
            Debug.Log("Levels will not be displayed!");
        // Display Quiz Scores
        if (progression.CanDisplayQuiz())
            DisplayQuizzes();
        else
            Debug.Log("Quizzes will not be displayed!");
        // Display Topic Grades
        DisplayGrades();
    }

    private void DisplayLevels()
    {
        Debug.Log("Levels are available and will start displaying.");
        foreach(Transform child in scrollContent.GetComponentInChildren<Transform>())
        {
            Destroy(child.gameObject);
        }
        int totalLevelCount;
        List<Level> levels = progression.GetLevelprogress(out totalLevelCount);
        lvlCompletedTxt.text = "Levels Completed: " + levels.Count + "/" + totalLevelCount;
        foreach(Level level in levels)
        {
            TextMeshProUGUI lvlScoreInstance = Instantiate(lvlScorePrefab, scrollContent);
            lvlScoreInstance.text = level.GetName() + ": " + level.GetScore() + "/" + level.GetTotalScore();
        }
    }

    private void DisplayQuizzes()
    {
        Debug.Log("Quizzes are available and will start displaying.");
        List<Quiz> quizzes = progression.GetQuizProgress();
        float averageScore = 0;
        int codeQuiz = 0, comCodeQuiz = 0, netQuiz = 0, comNetQuiz = 0, dataQuiz = 0, comDataQuiz = 0;
        foreach (Quiz quiz in quizzes)
        {
            if(quiz.QuizTaken())
            {
                averageScore += quiz.GetScore() / quiz.GetTotalQuestions();
                switch(quiz.category)
                {
                    case QuizCategory.Code:
                        comCodeQuiz++;
                        break;
                    case QuizCategory.Database:
                        comDataQuiz++;
                        break;
                    case QuizCategory.Network:
                        comNetQuiz++;
                        break;
                }
            }
            switch (quiz.category)
            {
                case QuizCategory.Code:
                    codeQuiz++;
                    break;
                case QuizCategory.Database:
                    dataQuiz++;
                    break;
                case QuizCategory.Network:
                    netQuiz++;
                    break;
            }
        }
        int totalCompletedQuizzes = comDataQuiz + comNetQuiz + comCodeQuiz;
        if (totalCompletedQuizzes > 0)
            averageScore /= totalCompletedQuizzes;
        else
            averageScore = 0;
        
        quizCompletedTxt.text = "Completed Quizzes: " + totalCompletedQuizzes + "/" + quizzes.Count;
        avgScoreTxt.text = "Average Score: " + Mathf.RoundToInt(averageScore * 100) + "%";
        codeQuizScore.text = "Code Quizzes: " + comCodeQuiz + "/" + codeQuiz;
        networkQuizScore.text = "Network Quizzes: " + comNetQuiz + "/" + netQuiz;
        databaseQuizScore.text = "Database Quizzes: " + comDataQuiz + "/" + dataQuiz;
    }

    private void DisplayGrades()
    {
        codeGradeTxt.text = "Code Tracing Grade: " + progression.GetTopicGrades(QuizCategory.Code);
        networkGradeTxt.text = "Network Forwarding Grade: " + progression.GetTopicGrades(QuizCategory.Network);
        databaseGradeTxt.text = "Database Querying Grade: " + progression.GetTopicGrades(QuizCategory.Database);
    }
}