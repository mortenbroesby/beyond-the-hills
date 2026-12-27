using System;
using System.Linq;
using Hills;

// Identical inputs for both builds, even if a candidate changes the cost of completion.
var topics = Enum.GetValues<Study>();
var kinds = Enum.GetValues<Kind>();
var town = new Town();
town.Workers[0].Task = Work.Studying;
foreach (var topic in topics)
    Console.WriteLine($"{topic} cost={town.StudyCost(topic)} prior={StudyRules.Prerequisite(topic)}");

foreach (var river in new[] { -1, 0 })
foreach (var partialTicks in new[] { 0, 1 })
for (int mask = 0; mask < 1 << topics.Length; mask++)
{
    town.RiverSource = river;
    foreach (var topic in topics)
        town.StudyProgress[(int)topic] = (mask & (1 << (int)topic)) == 0
            ? partialTicks : int.Parse(args[(int)topic]);
    Console.WriteLine($"river={river} partial={partialTicks} mask={mask} next={town.NextRiverStudy} buildings={string.Join(",", kinds.Where(town.Unlocked))}");
    foreach (var topic in topics)
    {
        town.Topic = topic;
        Console.WriteLine($"{topic} learned={town.Learned(topic)} available={town.CanStudy(topic)} remaining={town.RemainingStudy(topic)} queue={string.Join(",", topics.Where(town.CanQueue))}");
    }
}
