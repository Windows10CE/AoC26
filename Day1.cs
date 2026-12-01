#!/usr/bin/env dotnet
#:include Util.cs

var input = InputLines(1);

var ids = input.Select(long.Parse).CountBy(x => x).OrderByDescending(x => x.Value).ToArray();
var part1 = ids.Take(3).Select(x => x.Key).Aggregate((l, r) => l * r);
Console.WriteLine(part1);
var part2 = ids.TakeLast(3).Select(x => x.Key).Aggregate((l, r) => l * r);
Console.WriteLine(part2);
