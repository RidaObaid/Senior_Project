using System;
using System.Collections.Generic;
using UnityEngine;

public class Progression : MonoBehaviour
{

    List<Level> levelScores;
    List<Quiz> quizScores;
    LevelManager levelManager;
    QuizManager quizManager;
    bool isProgressAvailable;

    private void Awake()
    {
        levelManager = FindAnyObjectByType<LevelManager>();
        quizManager = FindAnyObjectByType<QuizManager>();
        isProgressAvailable = CanShowProgress();
        if (isProgressAvailable)
        {
            BuildListScores();
        }
    }

    public bool IsAvailable()
    {
        return isProgressAvailable;
    }

    public bool CanDisplayLevel()
    {
        if (levelScores == null || levelScores.Count <= 0)
            return false;
        return true;
    }

    public List<Level> GetLevelprogress(out int totalLevels)
    {
        totalLevels = levelManager.GetTotalLevelCount();
        return levelScores;
    }

    public bool CanDisplayQuiz()
    {
        if (quizScores == null || quizScores.Count <= 0)
            return false;
        return true;
    }

    public List<Quiz> GetQuizProgress()
    {
        return quizScores;
    }

    public string GetTopicGrades(QuizCategory topic)
    { 
        string grade;
        int puzzleType = GetPuzzleType(topic);
        //Find all the scores related to the topic
        List<float> scoresTopic = new List<float>();
        //add all the scores related to topic
        foreach(Quiz quiz in quizScores)
        {
            if(quiz.category == topic && quiz.QuizTaken())
            {
                scoresTopic.Add(quiz.GetScore()/quiz.questions.Length);
            }
        }
        //add all the scores of the puzzles in each level related tp the topic
        foreach(Level level in levelScores)
        {
            //We divide by 100 to get the percentage
            scoresTopic.Add(level.GetPuzzleScoreByIndex(puzzleType)/100f);
            if (topic == QuizCategory.Code)
                scoresTopic.Add(level.GetPuzzleScoreByIndex(puzzleType + 1)/100f);
        }
        //Add all the scores together
        float totalTopicScore = 0; int counter = 0;
        scoresTopic.ForEach((score) => {
            Debug.Log("Score " + counter + ": " + score);
            counter++;
            totalTopicScore += score; 
        });
        //Divide the total score with the number of puzzles solved and quizzes took
        float numericalGrade = totalTopicScore / scoresTopic.Count;
        grade = GetGrade(numericalGrade, scoresTopic.Count);
        return grade;
    }

    private string GetGrade(float numericalGrade, int scoreCount)
    {
        numericalGrade  *= 100;
        Debug.Log("The numerical Grade = " + numericalGrade + ", scoreCount = " + scoreCount);
        if (numericalGrade >= 95)
        {
            return "+A";
        }
        else if (numericalGrade >= 90)
        {
            return "A";
        }
        else if (numericalGrade >= 85)
        {
            return "+B";
        }
        else if (numericalGrade >= 80)
        {
            return "B";
        }
        else if (numericalGrade >= 75)
        {
            return "+C";
        }
        else if (numericalGrade >= 70)
        {
            return "C";
        }
        else if (numericalGrade >= 65)
        {
            return "+D";
        }
        else if (numericalGrade >= 60)
        {
            return "D";
        }
        else
        {
            return "F";
        }
    }

    private int GetPuzzleType(QuizCategory topic)
    {
        switch(topic)
        {
            case QuizCategory.Code:
                return 2;
            case QuizCategory.Network:
                return 1;
            case QuizCategory.Database:
                return 0;
            default:
                return -1;
        }
    }

    private void BuildListScores()
    {
        //Build scoreLists every time by calling all objects that implement 
        levelScores = new List<Level>();
        quizScores = new List<Quiz>();
        foreach(Level level in levelManager.GetLevels())
        {
            if(level.Completed())
                levelScores.Add(level);
        }
        foreach(Quiz quiz in quizManager.GetQuizzes())
        {
            quizScores.Add(quiz);
        }
    }

    private bool CanShowProgress()
    {
        if (levelManager != null && quizManager != null)
        {
            return true;
        }
        return false;
    }
}
