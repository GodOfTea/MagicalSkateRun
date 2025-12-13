using __Game.Scripts.Gameplay;
using Gameplay;
using UI;
using UnityEngine;

public class Game : MonoBehaviour
{
    [SerializeField] private Screens _screens;
    [SerializeField] private Player _player;
    [SerializeField] private LevelStarter _levelStarter;
    
    [Header("Levels")]
    [SerializeField] private Level _forest;
    [SerializeField] private Level _park;

    private Level _currentLevel;
    private Level[] _levels = null;
    
    private void Awake()
    {
        _levels = new []{_forest, _park};
        _currentLevel = _levels[0]; //todo: prefs - сохранение уровня на котором игрок проиграл
        _levelStarter.Init(_player);
        _levelStarter.SetLevel(_currentLevel);
        _screens.MenuScreen.GameStarted += StartGame;
        _screens.FadeScreen.OnFadeIn += SwitchLevel;
        _screens.FadeScreen.OnFadeOut += EnableNextLevel;
    }

    private void StartGame()
    {
        _screens.MenuScreen.GameStarted -= StartGame;
        EnableNextLevel();
    }
    
    private void EnteredPortalArea()
    {
        GameSpeed.GS.PauseIncrease();
        _player.MovePlayerToPortal();
    }

    private void StartLevelSwitching()
    {
        UnsubscribeFromLevelEvents();
        _screens.FadeScreen.DoFade();
    }

    private void SwitchLevel()
    {
        _currentLevel.Clear();
        _currentLevel = _levels[(_currentLevel == _levels[0]) ? 1 : 0];
        _levelStarter.SetLevel(_currentLevel);
        _player.ResetPlayer();
    }

    private void EnableNextLevel()
    {
        SubscribeToLevelEvents(); 
        _levelStarter.Play();
        GameSpeed.GS.ResumeIncrease();
    }
    
    private void SubscribeToLevelEvents()
    {
        _currentLevel.ReachedEndLevelSection += EnteredPortalArea;
        _currentLevel.PortalEntered += StartLevelSwitching;
    }
    
    private void UnsubscribeFromLevelEvents()
    {
        _currentLevel.ReachedEndLevelSection -= EnteredPortalArea;
        _currentLevel.PortalEntered -= StartLevelSwitching;
    }
}