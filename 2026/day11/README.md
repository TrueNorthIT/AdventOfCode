# Day 11

Use some inequality maths to solve our equations to get a(n) in terms of a(n+1)
This lets us slice our a(n) values appropriately

rules
  a(n+1) = ap(n) + op
  a(n+1) = op - a(n)

inverted
  a(n) = a(n+1) - op
  a(n) = op - a(n+1)

rule is applied if
  a(n) <> c(n)

rewrite in terms of a(n+1)
  a(n+1) <> op(n) + comp(n)
  a(n+1) >< op(n) - comp(n) : flips sign
