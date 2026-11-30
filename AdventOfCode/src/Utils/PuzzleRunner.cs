using System.Diagnostics;

namespace AdventOfCode;

public static class PuzzleRunner
{
    public static async Task Run(int year, int day)
    {
        Console.WriteLine($"\n\nPuzzle: {year} Day {day}\n\n");

        if (!Util.InitProject()) return;
        if (!await Util.InitPuzzle(year, day)) return;

        var puzzleInput = Util.GetPuzzleInput(year, day);
        var solution = Util.GetSolution(year, day);

        var timer = new Stopwatch();
        timer.Start();
        solution.Puzzle1(puzzleInput);
        timer.Stop();
        var puzzle1Time = timer.Elapsed;

        timer.Reset();

        timer.Start();
        solution.Puzzle2(puzzleInput);
        timer.Stop();
        var puzzle2Time = timer.Elapsed;

        Console.WriteLine($"\n\nPart 1 time: {puzzle1Time}\nPart 2 time: {puzzle2Time}\n");
    }
}
