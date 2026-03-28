using UnityEngine;

public class NavigatorButton : MonoBehaviour
{
    GameManager manager;

    public void ReturnMainMenu()
    {
        manager = FindAnyObjectByType<GameManager>();
        manager.MainMenu();
    }

    public void SettingsScreen()
    {
        manager = FindAnyObjectByType<GameManager>();
        manager.SettingsScreen();
    }
    public void DisplayLevels()
    {
        manager = FindAnyObjectByType<GameManager>();
        manager.DisplayLevels();
    }

    public void Play()
    {
        manager = FindAnyObjectByType<GameManager>();
        manager.Play();
    }

    public void Resume()
    {
        manager = FindAnyObjectByType<GameManager>();
        manager.Resume();
    }

    public void DisplayQuizMenu()
    {
        manager = FindAnyObjectByType<GameManager>();
        manager.DisplayQuizMenu();
    }

    public void DisplayProgression()
    {
        manager = FindAnyObjectByType<GameManager>();
        manager.DisplayProgression();
    }
}
