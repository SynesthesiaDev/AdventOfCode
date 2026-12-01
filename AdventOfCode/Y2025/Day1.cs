// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

namespace AdventOfCode.Y2025;

public class Day1 : ISolution
{
    public void Solve()
    {
        var password = 0;
        var password2 = 0;
        var current = 50;

        foreach (var line in IO.ReadInput(2025, 1))
        {
            var add = line.StartsWith('R');
            var number = int.Parse(line[1..]);

            for (int i = 0; i < number; i++)
            {
                current = add ? current + 1 : current - 1;
                if (current == 100) current = 0;
                if (current == -1) current = 99;
                if (current == 0) password2++;
            }

            if (current == 0) password++;
        }

        Log.Solution($"Solution 1: {password}");
        Log.Solution($"Solution 2: {password2}");
    }
}
