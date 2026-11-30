using AdventOfCode;

#pragma warning disable IDE0059 // Unnecessary assignment of a value
#pragma warning disable CS0162 // Unreachable code detected



/*
 * This project is meant to work by simply executing it. It will create all the files it needs to
 * run properly. If an error occurs during init, follow the instructions to resolve.
 *
 * Executing this will create the input file from AoC, it will also generate the Solution cs file.
 */

// Change the execution mode to handle different scenarios

const Mode mode = Mode.MostRecentPuzzle;
// When mode is set to Mode.SpecificPuzzle, these values will be used
var year = 2026;
var day = 1;
if (mode == Mode.MostRecentPuzzle)
{
    (year, day) = Util.GetMostRecentPuzzle();
}
await PuzzleRunner.Run(year, day);



#pragma warning restore IDE0059 // Unnecessary assignment of a value
#pragma warning restore CS0162 // Unreachable code detected