#!/usr/bin/env dotnet
#:include Util.cs

using System.Collections.Immutable;
using System.Diagnostics;
using System.Runtime.InteropServices;

var input = InputLines(7);

Dictionary<string, Node> nodes = [];
Dictionary<string, List<Node>> mentions = [];
foreach (var line in input)
{
    var words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    var id = words[0];
    Node node;
    switch (words[2])
    {
        case "at":
            var coords = words[3].Split(',');
            node = new AtNode(id, int.Parse(coords[0]), int.Parse(coords[1]));
            break;
        case "between":
            var node1 = words[3];
            var node2 = words[5];
            node = new AverageNode(id, node1, node2);
            mentions.GetValueOrAddDefault(node1).Add(node);
            mentions.GetValueOrAddDefault(node2).Add(node);
            break;
        case var delta:
            var from = words[4];
            var deltas = delta.Split(',');
            node = new DeltaNode(id, from, int.Parse(deltas[0]), int.Parse(deltas[1]));
            mentions.GetValueOrAddDefault(from).Add(node);
            break;
    }
    
    ref var existingNode = ref CollectionsMarshal.GetValueRefOrAddDefault(nodes, id, out var exists);
    if (exists)
    {
        existingNode = existingNode switch
        {
            TrySetNode tryNode => new TrySetNode(id, [.. tryNode.Possibilities, node]),
            var other => new TrySetNode(id, [other!, node]),
        };
    }
    else
    {
        existingNode = node;
    }
}

var shovelLocation = nodes["SHOVEL"].EnsureLocation(nodes, null);
Console.WriteLine($"{shovelLocation.X},{shovelLocation.Y}");

var queue = new Queue<string>(["X"]);
var seen = new HashSet<string>(["X"]);
while (queue.TryDequeue(out var node))
{
    if (nodes.TryGetValue(node, out var existing))
    {
        foreach (var dependency in existing.Dependencies)
        {
            if (seen.Add(dependency))
            {
                queue.Enqueue(dependency);
            }
        }
    }
    else
    {
        var others = mentions[node].Select(other => inverse(node, other)).ToImmutableArray();
        var replacementNode = others switch
        {
            [var single] => single,
            _ => new TrySetNode(node, others),
        };
        nodes[node] = replacementNode;
        foreach (var dependency in replacementNode.Dependencies)
        {
            if (seen.Add(dependency))
            {
                queue.Enqueue(dependency);
            }
        }

        static Node inverse(string id, Node node) => node switch
        {
            DeltaNode delta => new DeltaNode(id, delta.Id, -delta.DeltaX, -delta.DeltaY),
            AverageNode average => new InverseAverage(id, average.Id, average.Dependencies[0] == id ? average.Dependencies[1] : average.Dependencies[0]),
            _ => throw new UnreachableException(),
        };
    }
}

var xLocation = nodes["X"].EnsureLocation(nodes, []);
Console.WriteLine($"{xLocation.X},{xLocation.Y}");

public closed class Node(string id)
{
    public string Id => id;
    
    public (int X, int Y)? Location { get; set; }

    public abstract ImmutableArray<string> Dependencies { get; }

    protected abstract (int, int) Compute(Dictionary<string, Node> nodes, ImmutableHashSet<Node>? recursionCheckSet);

    public (int X, int Y) EnsureLocation(Dictionary<string, Node> nodes, ImmutableHashSet<Node>? recursionCheckSet)
    {
        if (recursionCheckSet?.Contains(this) is true)
        {
            throw new Exception($"Recursion on {id}");
        }
        if (Location is not { } location)
        {
            Location = location = Compute(nodes, recursionCheckSet?.Add(this));
        }

        return location;
    }
}

public sealed class AtNode(string id, int x, int y) : Node(id)
{
    public override ImmutableArray<string> Dependencies => [];
    override protected (int, int) Compute(Dictionary<string, Node> nodes, ImmutableHashSet<Node>? recursionCheckSet) => (x, y);
}

public sealed class DeltaNode(string id, string from, int deltaX, int deltaY) : Node(id)
{
    public int DeltaX => deltaX;
    public int DeltaY => deltaY;
    
    public override ImmutableArray<string> Dependencies => [from];

    override protected (int, int) Compute(Dictionary<string, Node> nodes, ImmutableHashSet<Node>? recursionCheckSet)
    {
        var origin = nodes[from].EnsureLocation(nodes, recursionCheckSet);
        return (origin.X + deltaX, origin.Y + deltaY);
    }
}

public sealed class AverageNode(string id, string first, string second) : Node(id)
{
    public override ImmutableArray<string> Dependencies { get; } = [first, second];

    override protected (int, int) Compute(Dictionary<string, Node> nodes, ImmutableHashSet<Node>? recursionCheckSet)
    {
        var node1 = nodes[first].EnsureLocation(nodes, recursionCheckSet);
        var node2 = nodes[second].EnsureLocation(nodes, recursionCheckSet);
        return ((node1.X + node2.X) / 2, (node1.Y + node2.Y) / 2);
    }
}

public sealed class TrySetNode(string id, ImmutableArray<Node> possibilities) : Node(id)
{
    public ImmutableArray<Node> Possibilities => possibilities;
        
    public override ImmutableArray<string> Dependencies { get; } = possibilities.SelectMany(x => x.Dependencies).Distinct().ToImmutableArray();

    override protected (int, int) Compute(Dictionary<string, Node> nodes, ImmutableHashSet<Node>? recursionCheckSet)
    {
        var exceptions = new List<Exception>();
        foreach (var attempt in possibilities)
        {
            try
            {
                return attempt.EnsureLocation(nodes, recursionCheckSet);
            }
            catch (Exception e)
            {
                exceptions.Add(e);
            }
        }

        throw new AggregateException($"Failed evaluation of {Id}", exceptions);
    }
}

public sealed class InverseAverage(string id, string middle, string far) : Node(id)
{
    public override ImmutableArray<string> Dependencies { get; } = [middle, far];

    override protected (int, int) Compute(Dictionary<string, Node> nodes, ImmutableHashSet<Node>? recursionCheckSet)
    {
        var middleNode = nodes[middle].EnsureLocation(nodes, recursionCheckSet);
        var farNode = nodes[far].EnsureLocation(nodes, recursionCheckSet);

        return (middleNode.X * 2 - farNode.X, middleNode.Y * 2 - farNode.Y);
    }
}
