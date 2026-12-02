#!/usr/bin/env dotnet
#:include Util.cs

using System.Diagnostics;

var input = InputText(2);

var distance = 0L;
foreach (var step in input)
{
    var value = step switch
    {
        'r' => 0,
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
        _ => throw new UnreachableException(),
    };
    var current = distance % 6;
    if (current >= value)
    {
        distance += 6 - current + value;
    }
    else
    {
        distance += value - current;
    }
}
Console.WriteLine(distance);

var values = input.ToLookup(x => x);
ReadOnlySpan<char> order = ['r', 'v', 'b', 'g', 'y', 'o'];
distance = 0;
foreach (var c in order)
{
    if (!values.Contains(c)) continue;
    var value = c switch
    {
        'r' => 0,
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
        _ => throw new UnreachableException(),
    };
    var count = values[c].Count();
    for (var i = 0; i < count; i++)
    {
        var current = distance % 6;
        if (current >= value)
        {
            distance += 6 - current + value;
        }
        else
        {
            distance += value - current;
        }
    }
}
Console.WriteLine(distance);
