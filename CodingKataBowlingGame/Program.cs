namespace CodingKataBowlingGame;

internal static class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Bowling Game Scorer");
        Console.WriteLine("Enter a bowling score card (e.g. 'XXXXXXXXXXXX' or '9-9-9-9-9-9-9-9-9-9-'):");
        string? scoreCard = Console.ReadLine();

        var game = new Game();
        if (scoreCard != null) ParseScoreCard(scoreCard, game);

        int finalScore = game.Score();
        Console.WriteLine($"The final score is: {finalScore}");
    }

    private static void ParseScoreCard(string scoreCard, Game game)
    {
        int frameFirstRoll = 0; // Tracks the pins in first roll for spare calculation
        bool isFirstRollInFrame = true;
    
        foreach (char c in scoreCard)
        {
            switch (c)
            {
                case 'X':
                    game.Roll(10); // Strike
                    isFirstRollInFrame = true; // Next roll starts a new frame
                    frameFirstRoll = 0;
                    break;
                case '/':
                    // Calculate pins needed to reach 10 from the first roll
                    game.Roll(10 - frameFirstRoll);
                    isFirstRollInFrame = true; // Next roll starts a new frame
                    frameFirstRoll = 0;
                    break;
                case '-':
                    game.Roll(0); // Missed roll
                    if (isFirstRollInFrame)
                    {
                        frameFirstRoll = 0;
                        isFirstRollInFrame = false;
                    }
                    else
                    {
                        isFirstRollInFrame = true; // Next roll starts a new frame
                    }
                    break;
                case '1':
                case '2':
                case '3':
                case '4':
                case '5':
                case '6':
                case '7':
                case '8':
                case '9':
                    int pins = int.Parse(c.ToString());
                    game.Roll(pins);
                    
                    if (isFirstRollInFrame)
                    {
                        frameFirstRoll = pins;
                        isFirstRollInFrame = false;
                    }
                    else
                    {
                        isFirstRollInFrame = true; // Next roll starts a new frame
                    }
                    break;
                default:
                    // Ignore other characters
                    break;
            }
        }
    }
}