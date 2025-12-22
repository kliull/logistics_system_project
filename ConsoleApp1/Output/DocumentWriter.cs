using System;

namespace LogisticsSystem
{
    static class PlanWriter
    {
        public static void Save(string folder, List<Courier> couriers)
        {
            foreach (var courier in couriers)
            {
                if (courier.Plan.Count == 0)
                    continue;
                string path = Path.Combine(folder, $"plan_{courier.Id}.txt");
                var lines = new List<string>();

                lines.Add($"План на день для \"{courier.Name} ({courier.Id})\":");
                foreach (var step in courier.Plan)
                    lines.Add(step.Format());

                File.WriteAllLines(path, lines);
            }
        }
    }
}
