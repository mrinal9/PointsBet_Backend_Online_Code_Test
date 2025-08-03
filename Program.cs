// See https://aka.ms/new-console-template for more information
using PointsBet_Backend_Online_Code_Test;

Console.WriteLine(StringFormatter.ToCommaSeparatedList(["test", "test2", "test3 "], "'"));
Console.WriteLine(StringFormatter.ToCommaSeparatedList([], "'"));
Console.WriteLine(StringFormatter.ToCommaSeparatedList(["", "test2", " "], "'"));


