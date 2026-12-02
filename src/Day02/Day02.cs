namespace AoC2026.Day02;

internal static class Day02
{
    internal static void Solve()
    {
        var program = File.ReadAllText("Day02/input.txt");

        // Part 1
        Console.WriteLine("The robot travel distance is:");
        Console.WriteLine(CalcRobotTravelDistance(program));
        
        // Part 2
        Console.WriteLine("After reordering the program, the robot travel distance is:");
        Console.WriteLine(CalcRobotTravelDistance(new string(program.ToArray().OrderBy(x => x, new ProgramInstructionComparer()).ToArray())));
    }

    private static int CalcRobotTravelDistance(string program)
    {
        int robotTravelDistance = GetDistance('r', program[0]);
        
        for (int i = 1; i < program.Length; i++)
            robotTravelDistance += GetDistance(program[i - 1], program[i]);
        
        return robotTravelDistance;
    }

    private static int GetDistance(char from, char to)
    {
        const string map = "roygbvroygbv";

        if (GetRank(from) == GetRank(to))
            return 6;
        else if (GetRank(to) > GetRank(from))
            return map.IndexOf(to) - map.IndexOf(from);
        else
            return map.LastIndexOf(to) - map.IndexOf(from);
    }

    private static int GetRank(char instruction)
    {
        return instruction switch
        {
            'r' => 0,
            'o' => 1,
            'y' => 2,
            'g' => 3,
            'b' => 4,
            'v' => 5,
            _ => 0
        };
    }
}
