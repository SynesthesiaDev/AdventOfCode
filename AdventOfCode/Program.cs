
using SynDev.Endstack.VirtualMachine;

namespace AdventOfCode;

internal class Program
{
    private static readonly int endstack_solution_day = 1;
    private const string base_folder = @"C:\Users\Synesthesia\RiderProjects\AdventOfCode\AdventOfCode\Y2026\";

    private static void Main(string[] args)
    {
        var file = Path.Join(base_folder, $"day{endstack_solution_day}.ends");
        var runtime = Runtime.FromFile(file);
        runtime.Run();
    }
}
