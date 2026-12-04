#!/usr/bin/env dotnet
#:include Util.cs

using System.Diagnostics;

var input = InputLines(4);

var instCount = 0;
foreach (var bar in input)
{
    instCount += instructionCountForBar(bar);
}
Console.WriteLine(instCount);

Console.WriteLine(instructionCountForBar(string.Concat(input)));

static int instructionCountForBar(string bar)
{
    if (!bar.AsSpan().ContainsAnyExcept('?'))
    {
        return 1;
    }
    moreInstructions: for (int i = 1; i <= bar.Length; i++)
    {
        for (int j = 0; j < i; j++)
        {
            char needed = '\0';
            for (int current = j; current < bar.Length; current += i)
            {
                var actual = bar[current];
                if (needed == '\0' && bar[current] != '?')
                {
                    needed = actual;
                    continue;
                }

                if (needed != '\0' && bar[current] != '?' && needed != bar[current])
                {
                    continue moreInstructions;
                }
            }
        }

        return i;
    }

    throw new UnreachableException();
}
