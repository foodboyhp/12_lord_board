using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using static GameMechanic;

public enum GameState { Init, PlayerInput, Processing, Refill, GameOver }

public class GameController : Singleton<GameController>
{
    [SerializeField] private Map m_Map;

    [Header("Debug")]
    [SerializeField, ReadOnly] private GameState m_CurrentState;
    public GameState CurrentState
    {
        get => m_CurrentState;
        private set => m_CurrentState = value;
    }
    [SerializeField, ReadOnly] private Character m_CurrentCharacter;
    public Character CurrentCharacter
    {
        get => m_CurrentCharacter;
        private set => m_CurrentCharacter = value;
    }

    private int m_CurrentTurn = 0; //0 for player, 1 for enemy
    private bool m_IsGameOver = false;
    private LevelData m_LevelData;

    void Start()
    {
        Setup();
        StartCoroutine(GameFlow());
    }

    private void Setup()
    {
        if (InputHandler.instance != null)
            InputHandler.instance.OnSwipe += m_Map.HandleSwipe;
    }

    private IEnumerator GameFlow()
    {
        yield return InitLevel();

        while (!m_IsGameOver)
        {
            yield return ProcessMatches();
            yield return HandlePlayerInput();
        }

        CurrentState = GameState.GameOver;
        Debug.Log("Game Over");
    }

    private IEnumerator InitLevel()
    {
        CurrentState = GameState.Init;
        m_LevelData = SOManager.instance.LevelListData.levelListData[0];
        m_Map.Initialize(m_LevelData.mapData);
        yield return new WaitForSeconds(0.5f);
    }

    private IEnumerator HandlePlayerInput()
    {
        CurrentState = GameState.PlayerInput;
        InputHandler.instance.EnableInput();

        yield return new WaitUntil(() => InputHandler.instance.HasSwapped);

        InputHandler.instance.DisableInput();
    }

    private IEnumerator ProcessMatches()
    {
        CurrentState = GameState.Processing;

        List<MatchResult> matches = GameMechanic.FindMatches(m_Map.Grid);

        if (matches.Count == 0)
        {
            m_Map.RevertLastSwap();
            m_Map.ClearTargetingMapBlock();
            yield break;
        }

        foreach (var match in matches)
        {
            m_Map.DestroyMatch(match.positions, CurrentCharacter);
        }

        yield return new WaitForSeconds(0.3f);
        yield return RefillBoard();
    }

    private IEnumerator RefillBoard()
    {
        CurrentState = GameState.Refill;

        while (true)
        {
            m_Map.ApplyGravity();
            yield return new WaitForSeconds(0.25f);

            bool filled = m_Map.FillEmptySlots();
            yield return new WaitForSeconds(0.25f);

            var newMatches = GameMechanic.FindMatches(m_Map.Grid);
            if (newMatches.Count > 0)
            {
                foreach (var match in newMatches)
                {
                    m_Map.DestroyMatch(match.positions, CurrentCharacter);
                }

                yield return new WaitForSeconds(0.3f);
            }
            else
            {
                break;
            }
        }

        m_Map.ClearTargetingMapBlock();
        yield return CheckWinCondition();
    }

    private IEnumerator CheckWinCondition()
    {
        if (GoalManager.instance.IsGoalComplete())
        {
            m_IsGameOver = true;
            Debug.Log("You Win!");
            yield return new WaitForSeconds(1f);
            // Show result screen here
        }
        else
        {
            yield return new WaitForSeconds(0.2f);
        }
    }
}
