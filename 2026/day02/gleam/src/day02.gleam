import gleam/int
import gleam/io
import gleam/string
import simplifile

pub fn main() {
  let assert Ok(input) = simplifile.read("../input.txt")
    as "No input.txt: save your puzzle input in this day's folder"
  io.println("Part 1: " <> int.to_string(part1(input)))
  io.println("Part 2: " <> int.to_string(part2(input)))
}

/// Input split into lines, tolerant of Windows line endings.
pub fn lines(input: String) -> List(String) {
  input |> string.replace("\r\n", "\n") |> string.trim |> string.split("\n")
}

pub fn part1(input: String) -> Int {
  let _ = lines(input)
  0
}

pub fn part2(input: String) -> Int {
  let _ = input
  0
}
