using System.Collections.Generic;
using System.IO;
using System.Xml.XPath;

var input_file = "csharp\\day_01_input.txt";

static List<uint> getIds(string input_file)
{
    List<uint> results = new List<uint>();
    using (StreamReader sr = File.OpenText(input_file))
    {
        string s;
        while ((s = sr.ReadLine()) != null)
        {
            results.Add(uint.Parse(s));
        }
    }

    return results;
}

List<uint> ids = getIds(input_file);

var sorted_ids = new Dictionary<uint,uint>();

foreach (var id in ids)
{
    var cnt = 0U;
    if (sorted_ids.ContainsKey(id))
    {
        cnt = sorted_ids[id];

    }

    sorted_ids[id] = cnt+1;
}

var cnts = new List<uint>();
foreach (var id in sorted_ids)
{
   
    cnts.Add(id.Value);
}

cnts.Sort();
var first = cnts[cnts.Count-1];
var second = cnts[cnts.Count-2];
var third = cnts[cnts.Count-3];

foreach (var c in cnts)
{
    Console.WriteLine(c);
}


var foundIds = new List<uint>();
foreach (var entry in sorted_ids)
{
    if (entry.Value == first || entry.Value == second || entry.Value == third)
    {
        foundIds.Add(entry.Key);
    }
}
var result = 1U;
foreach(var n in foundIds)
{
    result = result * n;    
}
Console.WriteLine($"result: {result}");

var first_least = cnts[0];
var second_least = cnts[1];
var third_least = cnts[2];

var leastFoundIds = new List<uint>();
foreach (var entry in sorted_ids)
{
    if(entry.Value == first_least || entry.Value == second_least || entry.Value == third_least)
    {
        leastFoundIds.Add(entry.Key);
    }
}

var result_part2 = 1U;
foreach(var n in leastFoundIds)
{
    result_part2 = result_part2 * n;
}
Console.WriteLine($"result 2: {result_part2}");