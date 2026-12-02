/// Shared Advent of Code runner. Day scripts load this; you shouldn't need to edit it.
module Aoc

open System.IO

/// Split the input into lines.
let lines (input: string) = input.Split('\n')

let private read dayDir name =
    let path = Path.Combine(dayDir, name)
    if File.Exists path then Some(File.ReadAllText(path).ReplaceLineEndings("\n").Trim()) else None

/// With --sample: check both parts against the puzzle's sample answers.
/// Otherwise: print both answers for input.txt.
let run scriptDir (part1, sample1: int64) (part2, sample2: int64) =
    let dayDir = Path.GetFullPath(Path.Combine(scriptDir, ".."))
    let require name =
        read dayDir name
        |> Option.defaultWith (fun () ->
            eprintfn "No %s: save it in %s" name dayDir
            exit 1)

    if fsi.CommandLineArgs |> Array.contains "--sample" then
        let sample = require "sample.txt"
        let sampleForPart2 = read dayDir "sample2.txt" |> Option.defaultValue sample
        for label, solve, input, expected in
            [ "Part 1", part1, sample, sample1
              "Part 2", part2, sampleForPart2, sample2 ] do
            let got: int64 = solve input
            let verdict = if got = expected then "PASS" else "FAIL"
            printfn "%s: %s  got %d, expected %d" label verdict got expected
    else
        let input = require "input.txt"
        printfn "Part 1: %d" (part1 input)
        printfn "Part 2: %d" (part2 input)
