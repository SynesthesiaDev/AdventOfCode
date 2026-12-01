// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

namespace AdventOfCode;

public static class Log
{
    public static void Write(string text) => Console.WriteLine(text);
    public static void Write(int number) => Write(number.ToString());


    public static void Solution(int number) => Solution(number.ToString());

    public static void Solution(string text)
    {
        Console.WriteLine();
        Console.WriteLine(text);
    }
}
