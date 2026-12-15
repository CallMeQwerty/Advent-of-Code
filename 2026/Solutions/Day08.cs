using AoC26.Core;

namespace AoC26.Solutions;

public class Day08 : ISolution
{
    public string Title => "Day 8: Word Pass";

    // The input, hardcoded
    private const string Seed = "abcde";
    private const int PasswordStart = 60;
    private const int PasswordLength = 8;

    // Implementation for Part 1
    public string SolvePart1(string input)
    {
        List<char> text = [.. Seed];

        for (var i = 1; text.Count < PasswordStart + PasswordLength; i++)
        {
            var piece = text.GetRange(i - 1, i);
            piece.Reverse();
            text.AddRange(piece);
        }

        return new string([.. text.GetRange(PasswordStart - 1, PasswordLength)]);
    }

    // Implementation for Part 2
    public string SolvePart2(string input)
    {
        var increasedStart = PasswordStart + 100000000000000;
        var password = new char[PasswordLength];

        for (var k = 0; k < PasswordLength; k++)
        {
            password[k] = CharAt(increasedStart + k);
        }

        return new string(password);
    }

    private static char CharAt(long position)
    {
        if (position <= Seed.Length) return Seed[(int)position - 1];

        var round = RoundOf(position);
        var offset = position - LengthAfter(round - 1);

        return CharAt(2 * round - offset);
    }

    private static long RoundOf(long position)
    {
        var round = (long)Math.Sqrt(2.0 * (position - Seed.Length));

        while (LengthAfter(round) < position) round++;
        while (round > 1 && LengthAfter(round - 1) >= position) round--;

        return round;
    }

    private static long LengthAfter(long rounds) => Seed.Length + rounds * (rounds + 1) / 2;
}
