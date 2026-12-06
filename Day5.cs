#!/usr/bin/env dotnet
#:include Util.cs

using System.Diagnostics;

var input = InputText(5);

var instructions = input.Split(' ').Select(x => parse(x)).Distinct().ToArray();

var set = new HashSet<long>();
recurse(instructions, set, 0, 3);
Console.WriteLine(set.Sum());
set.Clear();
recurse(instructions, set, 0, null);
Console.WriteLine(set.Sum());

static void recurse(ReadOnlySpan<Instruction> instructions, HashSet<long> set, long current, int? maxDepth)
{
    foreach (var instruction in instructions)
    {
        var next = apply(instruction, current);
        if (set.Add(next) && maxDepth is > 1 or null)
        {
            recurse(instructions, set, next, unchecked(maxDepth - 1));
        }
    }
}

static long apply(Instruction instruction, long current)
{
    unchecked
    {
        var next = instruction switch
        {
            Append append => long.Parse(current + append.Value),
            Multiply multiply => current * multiply.Value,
            Divide divide => current / divide.Value,
            Replace replace => long.Parse(current.ToString().Replace(replace.Start, replace.End)),
            Octal => long.Parse(Convert.ToString(current, 8)),
            Backspace => current < 10 ? 0 : long.Parse(current.ToString().AsSpan(..^1)),
            _ => throw new UnreachableException(),
        };
        return next < 10_000 ? next : current;
    }
}

static Instruction parse(ReadOnlySpan<char> instruction)
{
    switch (instruction[1..^1])
    {
        case ['*', .. var rest]:
            return new Multiply(int.Parse(rest));
        case ['/', .. var rest]:
            return new Divide(int.Parse(rest));
        case "oct":
            return new Octal();
        case "bksp":
            return new Backspace();
        case var span when span.Contains('>'):
            Span<Range> ranges = stackalloc Range[2];
            span.Split(ranges, "->");
            return new Replace(span[ranges[0]].ToString(), span[ranges[1]].ToString());
        case var span:
            return new Append(span.ToString());
    }
}

public closed record Instruction;
public sealed record Append(string Value) : Instruction;
public sealed record Multiply(int Value) : Instruction;
public sealed record Divide(int Value) : Instruction;
public sealed record Replace(string Start, string End) : Instruction;
public sealed record Octal : Instruction;
public sealed record Backspace : Instruction;
