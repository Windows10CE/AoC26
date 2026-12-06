#!/usr/bin/env dotnet
#:include Util.cs

using System.Collections.Immutable;
using System.Runtime.InteropServices;

var input = InputLines(6);

Dictionary<int, Node> nodes = [];
foreach (var line in input)
{
    var split = line.Split('-');
    var id = int.Parse(split[0]);
    ref var node = ref CollectionsMarshal.GetValueRefOrAddDefault(nodes, id, out _);
    node ??= new Node(id);
    foreach (var other in split[1].Split(','))
    {
        var otherId = int.Parse(other);
        ref var otherNode = ref CollectionsMarshal.GetValueRefOrAddDefault(nodes, otherId, out _);
        otherNode ??= new Node(otherId);
        node.Edges.Add(otherNode);
        otherNode.Edges.Add(node);
    }
}

var corners = nodes.Values.Where(node => node.Edges.Count == 2).ToHashSet();
var cornerPaths = corners.ToDictionary(static corner => corner, static corner => dijkstras(corner));

var cornerPathCostSets = cornerPaths.Values.Select(static paths => paths.Select(path => (End: path.Key, Cost: path.Value.Count)));
var middleNode = cornerPathCostSets.Aggregate(static (acc, next) => acc.Intersect(next)).Single();
Console.WriteLine(middleNode.End.Id);

// sorting by ID here just to make it stable
var origin = corners.MinBy(node => node.Id)!;
var axes = cornerPaths[origin].Where(node => corners.Contains(node.Key)).OrderBy(static corner => corner.Value.Count).ThenBy(static corner => corner.Key.Id).Take(1..3).ToArray();
var (xAxis, yAxis) = (axes[0], axes[1]);

foreach (var (index, node) in xAxis.Value.Index())
{
    node.X = index;
}
foreach (var (index, node) in yAxis.Value.Index())
{
    node.Y = index;
}
var xQueue = new Queue<Node>(xAxis.Value);
while (xQueue.TryDequeue(out var nextX))
{
    foreach (var edge in nextX.Edges)
    {
        if (edge.X == -1)
        {
            edge.X = nextX.X;
            xQueue.Enqueue(edge);
            break;
        }
    }
}
var yQueue = new Queue<Node>(yAxis.Value);
while (yQueue.TryDequeue(out var nextY))
{
    foreach (var edge in nextY.Edges)
    {
        if (edge.Y == -1)
        {
            edge.Y = nextY.Y;
            yQueue.Enqueue(edge);
            break;
        }
    }
}

Console.WriteLine(nodes[1]);
Console.WriteLine(nodes[2]);
Console.WriteLine(nodes[3]);
Console.WriteLine(nodes[2026]);

static Dictionary<Node, ImmutableList<Node>> dijkstras(Node start)
{
    var queue = new Queue<(Node Node, ImmutableList<Node> Path)>(start.Edges.Select(node => (node, (ImmutableList<Node>)[start, node])));
    var result = new Dictionary<Node, ImmutableList<Node>>
    {
        { start, [start] },
    };
    while (queue.TryDequeue(out var next))
    {
        foreach (var possible in next.Node.Edges)
        {
            ref var list = ref CollectionsMarshal.GetValueRefOrAddDefault(result, possible, out var exists);
            if (!exists)
            {
                list = next.Path.Add(possible);
                queue.Enqueue((possible, list));
            }
        }
    }

    return result;
}

public sealed class Node(int id)
{
    public int Id { get; } = id;
    public HashSet<Node> Edges { get; } = [];

    public int X { get; set; } = -1;
    public int Y { get; set; } = -1;

    public override int GetHashCode() => Id;
    public override bool Equals(object? obj) => obj is Node other && Id == other.Id;

    public override string ToString() => $"{Id} = {X},{Y}";
}
