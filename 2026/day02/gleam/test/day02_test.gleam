import day02
import gleeunit
import simplifile

pub fn main() {
  gleeunit.main()
}

// Answers the puzzle text gives for the sample input.
const part1_answer = 0

const part2_answer = 0

pub fn part1_test() {
  let assert Ok(sample) = simplifile.read("../sample.txt")
  assert day02.part1(sample) == part1_answer
}

// Part 2 uses sample2.txt if the puzzle gives a different sample, else sample.txt.
pub fn part2_test() {
  let assert Ok(sample) = case simplifile.read("../sample2.txt") {
    Ok(text) -> Ok(text)
    Error(_) -> simplifile.read("../sample.txt")
  }
  assert day02.part2(sample) == part2_answer
}
