#!/usr/bin/env dotnet
#:include Util.cs

#:package Microsoft.Z3@4.12.2

using Microsoft.Z3;

var input = InputLines(7);

var ctx = new Context();
var solver = ctx.MkSolver();

Dictionary<string, (RealExpr X, RealExpr Y)> nodePositions = [];
foreach (var line in input)
{
    var words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    var id = words[0];
    var (x, y) = nodePositions.GetOrAddValue(id, makeCoordinates);
    switch (words[2])
    {
        case "at":
            var coords = words[3].Split(',');
            solver.Assert(
                ctx.MkEq(x, ctx.MkReal(coords[0])),
                ctx.MkEq(y, ctx.MkReal(coords[1]))
            );
            break;
        case "between":
            var (x2, y2) = nodePositions.GetOrAddValue(words[3], makeCoordinates);
            var (x3, y3) = nodePositions.GetOrAddValue(words[5], makeCoordinates);
            solver.Assert(
                ctx.MkEq(x, ctx.MkDiv(ctx.MkAdd(x2, x3), ctx.MkReal(2))),
                ctx.MkEq(y, ctx.MkDiv(ctx.MkAdd(y2, y3), ctx.MkReal(2)))
            );
            break;
        case var delta:
            var (sourceX, sourceY) = nodePositions.GetOrAddValue(words[4], makeCoordinates);
            var deltas = delta.Split(',');
            solver.Assert(
                ctx.MkEq(x, ctx.MkAdd(sourceX, ctx.MkReal(deltas[0]))),
                ctx.MkEq(y, ctx.MkAdd(sourceY, ctx.MkReal(deltas[1])))
            );
            break;
    }

    (RealExpr, RealExpr) makeCoordinates(string key) => (ctx.MkRealConst($"{key}_X"), ctx.MkRealConst($"{key}_Y"));
}

solver.Check();

var (shovelX, shovelY) = nodePositions["SHOVEL"];
Console.WriteLine($"{solver.Model.Eval(shovelX)},{solver.Model.Eval(shovelY)}");

var (xx, xy) = nodePositions["X"];
Console.WriteLine($"{solver.Model.Eval(xx)},{solver.Model.Eval(xy)}");
