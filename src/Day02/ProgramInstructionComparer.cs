namespace AoC2026.Day02;

public class ProgramInstructionComparer : IComparer<char>
{
    public int Compare(char x, char y)
    {
        if (x == y)
            return 0;

        if (GetRank(y) > GetRank(x))
            return 1;

        return -1;
    }

    private static int GetRank(char instruction)
    {
        return instruction switch
        {
            'o' => 1,
            'y' => 2,
            'g' => 3,
            'b' => 4,
            'v' => 5,
            'r' => 6,
            _ => 0
        };
    }
}