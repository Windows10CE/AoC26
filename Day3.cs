#!/usr/bin/env python3 dotnet
#:include Util.cs

var input = InputLines(3);

const char tree = '#';

var count1 = 0L;
var count2 = 0L;
for (int y = 0; y < input.Length - 1; y++)
{
    for (int x = 0; x < input[0].Length - 1; x++)
    {
        for (int add = 1; add < input.Length; add++)
        {
            for (int add2 = 0; add2 < add; add2++)
            {
                var add1 = add - add2;
                if (isTree(y, x) && isTree(y + add2, x + add1) && isTree(y + add, x + add1 - add2) && isTree(y + add1, x - add2))
                {
                    if (add2 == 0)
                    {
                        count1++;
                    }

                    count2++;
                }

                bool isTree(int y2, int x2) => y2 >= 0 && y2 < input.Length && x2 >= 0 && x2 < input[0].Length && input[y2][x2] == tree;
            }
        }
    }
}
Console.WriteLine(count1);
Console.WriteLine(count2);
