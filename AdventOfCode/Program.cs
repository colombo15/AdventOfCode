using AdventOfCode;

/*
 * This project is meant to work by simply executing it. It will create all the files it needs to
 * run properly. If an error occurs during init, follow the instructions to resolve.
 *
 * Executing this will create the input file from AoC, it will also generate the Solution cs file.
 */


// Change the execution mode to handle different scenarios

// const Mode mode = Mode.MostRecentPuzzle;
const Mode mode = Mode.SpecificPuzzle;



// When mode is set to Mode.SpecificPuzzle, these values will be used
#pragma warning disable IDE0059 // Unnecessary assignment of a value
var year = 2025;
var day = 9;
#pragma warning restore IDE0059 // Unnecessary assignment of a value

if (mode == Mode.MostRecentPuzzle)
{
    #pragma warning disable CS0162 // Unreachable code detected
    (year, day) = Util.GetMostRecentPuzzle();
    #pragma warning restore CS0162 // Unreachable code detected
}

await PuzzleRunner.Run(year, day);