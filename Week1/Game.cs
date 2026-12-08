using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

public enum GuessResult
{
    Correct,
    TooLow,
    TooHigh,
    GameOver
}

public class Level 
{

    private int _randomNumber;

    //Settings
    public string Name;
    public int Min;
    public int Max;
    public int MaxAttempts;

    //private set only allows values to be set within the class
    public int UsedAttempts { get; private set; }
    public bool IsOutOfAttempts { get; private set; }
    public bool hasWon { get; private set; }
    public int randomNumber => _randomNumber;


    public Level(string name, int min, int max, int maxAttempts)
    {
        Name = name;
        Min = min;
        Max = max + 1;
        MaxAttempts = maxAttempts;
    }

    public void Play(Random number)
    {
        _randomNumber = number.Next(Min, Max);
        UsedAttempts = 0;
        IsOutOfAttempts = false;
        hasWon = false;
    }

    public bool IsInRange(int guess)
    {
        return guess >= Min && guess <= Max;
    }

    public GuessResult Guess(int guess)
    {
        UsedAttempts++;

        if (guess == _randomNumber) 
        {
            hasWon = true;
            return GuessResult.Correct;
        }

        if (UsedAttempts >= MaxAttempts) 
        {

            IsOutOfAttempts = true;
            return GuessResult.GameOver;
        }

        if (guess > _randomNumber) return GuessResult.TooHigh;

        return GuessResult.TooLow;


    }


}

public class Game 
{

    private readonly List<Level> _levels;
    private readonly Random _randomNumber;
    private int _index;

    public int Score;
    public bool HasNextLevel => _index < _levels.Count;
    public bool IsGameOver;

    public Game(List<Level> levels, Random randomNumber)
    {
        _levels = levels;
        _randomNumber = randomNumber;
    }

    public Level StartLevel()
    {
        Level level = _levels[_index];
        level.Play(_randomNumber);
        return level;
    }

    public void FinishLevel()
    {
        Level level = _levels[_index];
        
        if (level.hasWon)
        {
            Score = level.MaxAttempts - level.UsedAttempts + 1;
        }

        if (level.IsOutOfAttempts)
        {
            IsGameOver = true;
        }

        _index++;
    }

}