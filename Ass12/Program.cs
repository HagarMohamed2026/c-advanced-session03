using System;
using System.Collections.Generic;

//Exercise 1:

List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

Console.WriteLine(string.Join(", ", grades));
Console.WriteLine($"Count: {grades.Count}");
Console.WriteLine($"First: {grades[0]}, Last: {grades[grades.Count - 1]}");

grades.Sort();
Console.WriteLine(string.Join(", ", grades));

int firstAbove90 = grades.Find(g => g > 90);
Console.WriteLine($"First above 90: {firstAbove90}");

List<int> failing = grades.FindAll(g => g < 75);
Console.WriteLine($"Failing: {string.Join(", ", failing)}");

grades.RemoveAll(g => g < 75);

Console.WriteLine($"Has 100: {grades.Contains(100)}");

List<string> gradeStrings = grades.ConvertAll(g => $"Grade: {g}");


//Exercise 2:

SortedList<int, string> leaderboard = new SortedList<int, string>
{
    { 500, "Ahmed" }, { 200, "Sara" }, { 800, "Ali" }, { 350, "Mona" }
};

foreach (var entry in leaderboard)
    Console.WriteLine($"{entry.Key}: {entry.Value}");

Console.WriteLine($"First key: {leaderboard.Keys[0]}");
Console.WriteLine($"First value: {leaderboard.Values[0]}");

Console.WriteLine($"500 exists: {leaderboard.ContainsKey(500)}");

if (leaderboard.TryGetValue(999, out string player))
    Console.WriteLine(player);
else
    Console.WriteLine("No player with score 999");

leaderboard.Remove(200);
foreach (var entry in leaderboard)
    Console.WriteLine($"{entry.Key}: {entry.Value}");


//Exercise 3:

Dictionary<string, string> phoneBook = new Dictionary<string, string>
{
    { "Ahmed", "01011111111" }, { "Sara", "01122222222" },
    { "Ali", "01233333333" }, { "Mona", "01544444444" }
};

phoneBook["Omar"] = "01055555555";

try
{
    phoneBook.Add("Ahmed", "01099999999");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

bool added = phoneBook.TryAdd("Sara", "01100000000");
Console.WriteLine($"TryAdd succeeded: {added}");

if (!phoneBook.ContainsKey("Youssef"))
    Console.WriteLine("Youssef doesn't exist");

string number = phoneBook.GetValueOrDefault("Youssef", "Not Found");
Console.WriteLine(number);

Console.WriteLine(string.Join(", ", phoneBook.Keys));
Console.WriteLine(string.Join(", ", phoneBook.Values));


//Exercise 4:

HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

emails.Add("ahmed@test.com");
emails.Add("AHMED@test.com");
emails.Add("sara@test.com");
emails.Add("Sara@Test.Com");

Console.WriteLine($"Count: {emails.Count}");
// Count is 2: the comparer ignores case, so duplicates are not added.

HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

HashSet<int> union = new HashSet<int>(setA);
union.UnionWith(setB);
Console.WriteLine($"Union: {string.Join(", ", union)}");

HashSet<int> intersect = new HashSet<int>(setA);
intersect.IntersectWith(setB);
Console.WriteLine($"Intersect: {string.Join(", ", intersect)}");

HashSet<int> except = new HashSet<int>(setA);
except.ExceptWith(setB);
Console.WriteLine($"Except: {string.Join(", ", except)}");

HashSet<int> small = new HashSet<int> { 1, 2 };
Console.WriteLine($"Is subset: {small.IsSubsetOf(setA)}");


//Exercise 5:

Queue<string> printQueue = new Queue<string>();
printQueue.Enqueue("Report.pdf");
printQueue.Enqueue("Invoice.pdf");
printQueue.Enqueue("Letter.docx");
printQueue.Enqueue("Resume.pdf");
printQueue.Enqueue("Photo.jpg");

Console.WriteLine(string.Join(", ", printQueue));
Console.WriteLine($"Count: {printQueue.Count}");

Console.WriteLine($"Next: {printQueue.Peek()}");

while (printQueue.Count > 0)
    Console.WriteLine($"Printing: {printQueue.Dequeue()}");

bool dequeued = printQueue.TryDequeue(out string document);
Console.WriteLine($"TryDequeue succeeded: {dequeued}");


//Exercise 6:

Stack<string> history = new Stack<string>();

history.Push("google.com");
history.Push("github.com");
history.Push("stackoverflow.com");
history.Push("youtube.com");
history.Push("claude.ai");

Console.WriteLine($"Current page: {history.Peek()}");


for (int i = 0; i < 3; i++)
    Console.WriteLine($"Leaving: {history.Pop()}");


Console.WriteLine($"Current page: {history.Peek()}");


history.Clear();
bool popped = history.TryPop(out string page);
Console.WriteLine($"TryPop succeeded: {popped}");