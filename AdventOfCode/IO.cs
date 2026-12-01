// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

namespace AdventOfCode;

// ReSharper disable once InconsistentNaming
public static class IO
{
    private const string base_path = @"C:\Users\Synesthesia\RiderProjects\AdventOfCode\AdventOfCode\inputs";

    public static List<string> ReadInput(int year, int day) => [.. File.ReadAllLines(Path.Join(base_path, $"{year}/day_{day}.txt"))];
}
