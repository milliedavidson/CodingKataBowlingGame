namespace CodingKataBowlingGame;

public class Game
{
    private readonly int[] _bowlingRolls = new int[21];

    private int _currentRollNumber = 0;

    private void RollBowlingBall(int pins)
    {
        _bowlingRolls[_currentRollNumber++] = pins;
    }
    
    // Alias method for consistency with Program.cs
    public void Roll(int pins)
    {
        RollBowlingBall(pins);
    }
    
    public int Score()
    {
        return CalculateScore();
    }
    
    private int CalculateScore()
    {
        var score = 0;
        var frameIndex = 0;

        for (var frame = 0; frame < 10; frame++)
        {
            if (IsAStrike(frameIndex))
            {
                // Strike = 10 + next 2 rolls
                score += 10 + StrikeBonus(frameIndex);
                frameIndex++;
            }
            else if (IsASpare(frameIndex))
            {
                // Spare = 10 + next roll
                score += 10 + SpareBonus(frameIndex);
                frameIndex += 2;
            }
            else
            {
                // Open frame = sum of rolls in the frame
                score += SumOfBallsInFrame(frameIndex);
                frameIndex += 2;
            }
        }

        return score;
    }
    
    private bool IsAStrike(int frameIndex)
    {
        return _bowlingRolls[frameIndex] == 10;
    }

    private bool IsASpare(int frameIndex)
    {
        return _bowlingRolls[frameIndex] + _bowlingRolls[frameIndex +1] == 10;
    }

    private int StrikeBonus(int frameIndex)
    {
        return _bowlingRolls[frameIndex + 1] + _bowlingRolls[frameIndex + 2];
    }

    private int SpareBonus(int frameIndex)
    {
        return _bowlingRolls[frameIndex + 2];
    }
    
    private int SumOfBallsInFrame(int frameIndex)
    {
        return _bowlingRolls[frameIndex] + _bowlingRolls[frameIndex + 1];
    }
 }