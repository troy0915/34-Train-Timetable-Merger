using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Service
{
    public DateTime Time { get; }
    public string Line { get; }
    public int Platform { get; set; } = -1; 

    public Service(DateTime time, string line)
    {
        Time = time;
        Line = line;
    }

    public override string ToString()
    {
        return $"{Time:HH:mm} {Line,-5} Platform: {Platform}";
    }
}

public class ScheduleMerger
{
    private readonly TimeSpan turnaroundTime;
    private readonly int platformCount;

    public ScheduleMerger(TimeSpan turnaroundTime, int platformCount)
    {
        this.turnaroundTime = turnaroundTime;
        this.platformCount = platformCount;
    }

    public (List<Service> merged, List<string> conflicts) MergeAndAssign(
        List<Service> line1,
        List<Service> line2)
    {
        var merged = line1.Concat(line2)
                          .OrderBy(s => s.Time)
                          .ToList();

        var conflicts = new List<string>();

        var platformAvailable = new DateTime[platformCount]; 

        foreach (var service in merged)
        {
            bool assigned = false;

            for (int p = 0; p < platformCount; p++)
            {
                if (platformAvailable[p] <= service.Time)
                {
                    service.Platform = p + 1; 
                    platformAvailable[p] = service.Time + turnaroundTime;
                    assigned = true;
                    break;
                }
            }

            if (!assigned)
            {
                conflicts.Add($"Conflict: {service.Line} at {service.Time:HH:mm} cannot be assigned (no platform free)");
            }
        }

        return (merged, conflicts);
    }
}
namespace _34__Train_Timetable_Merger
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var line1 = new List<Service>
        {
            new Service(DateTime.Today.AddHours(9), "LineA"),
            new Service(DateTime.Today.AddHours(9.5), "LineA"),
            new Service(DateTime.Today.AddHours(10), "LineA")
        };

            var line2 = new List<Service>
        {
            new Service(DateTime.Today.AddHours(9.25), "LineB"),
            new Service(DateTime.Today.AddHours(9.75), "LineB"),
            new Service(DateTime.Today.AddHours(10.25), "LineB")
        };

            var merger = new ScheduleMerger(TimeSpan.FromMinutes(20), platformCount: 2);

            var (merged, conflicts) = merger.MergeAndAssign(line1, line2);

            Console.WriteLine("Merged Schedule:");
            foreach (var s in merged)
            {
                Console.WriteLine(s);
            }

            Console.WriteLine("\nConflicts:");
            if (conflicts.Count == 0)
                Console.WriteLine("None");
            else
                foreach (var c in conflicts)
                    Console.WriteLine(c);
        }
    }
}
