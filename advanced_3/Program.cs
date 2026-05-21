using System;
using System.Collections.Generic;
using System.Linq;

namespace advanced_3
{
    class Program
    {
        static void Main()
        {
            // ===== Exercise 1: Student Grade Manager =====
            // Collection: List<int> — ordered, allows duplicates, supports sorting and LINQ
            Console.WriteLine("========== Exercise 1: Grade Manager ==========\n");

            // Create collection with grades
            List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

            // Print collection, Count, first and last
            Console.WriteLine("=== Original Grades ===");
            Console.WriteLine($"Grades: {string.Join(", ", grades)}");
            Console.WriteLine($"Count: {grades.Count}");
            Console.WriteLine($"First: {grades.First()}");
            Console.WriteLine($"Last:  {grades.Last()}");

            // Sort ascending
            grades.Sort();
            Console.WriteLine("\n=== Sorted Grades ===");
            Console.WriteLine($"Sorted: {string.Join(", ", grades)}");

            // First grade above 90
            int firstAbove90 = grades.First(g => g > 90);
            Console.WriteLine($"\nFirst grade above 90: {firstAbove90}");

            // All grades below 75 (failing)
            List<int> failing = grades.Where(g => g < 75).ToList();
            Console.WriteLine($"\nFailing grades (below 75): {string.Join(", ", failing)}");

            // Remove all failing grades
            grades.RemoveAll(g => g < 75);
            Console.WriteLine($"\nAfter removing failing: {string.Join(", ", grades)}");

            // Check if any grade equals 100
            bool hasHundred = grades.Any(g => g == 100);
            Console.WriteLine($"\nAny grade = 100? {hasHundred}");

            // Create List<string> where each grade becomes "Grade: X"
            List<string> gradeStrings = grades.Select(g => $"Grade: {g}").ToList();
            Console.WriteLine("\n=== Grade Strings ===");
            foreach (var s in gradeStrings)
                Console.WriteLine(s);

            // ===== Exercise 2: Leaderboard =====
            // Collection: SortedDictionary<int, string> — auto-sorts by key (score)
            Console.WriteLine("\n========== Exercise 2: Leaderboard ==========\n");

            // SortedDictionary sorts by key (score) automatically
            SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>();

            // Add players
            leaderboard.Add(500, "Ahmed");
            leaderboard.Add(200, "Sara");
            leaderboard.Add(800, "Ali");
            leaderboard.Add(350, "Mona");

            // Print all entries (auto-sorted by score)
            Console.WriteLine("=== Leaderboard ===");
            foreach (var entry in leaderboard)
                Console.WriteLine($"  Score: {entry.Key} => {entry.Value}");

            // First key and first value
            Console.WriteLine($"\nFirst Key (lowest score): {leaderboard.Keys.First()}");
            Console.WriteLine($"First Value: {leaderboard.Values.First()}");

            // Check if score 500 exists
            Console.WriteLine($"\nScore 500 exists? {leaderboard.ContainsKey(500)}");

            // Safely get player with score 999
            bool found = leaderboard.TryGetValue(999, out string player);
            Console.WriteLine($"\nPlayer with score 999: {(found ? player : "Not Found")}");

            // Remove player with score 200
            leaderboard.Remove(200);
            Console.WriteLine("\n=== After Removing Score 200 ===");
            foreach (var entry in leaderboard)
                Console.WriteLine($"  Score: {entry.Key} => {entry.Value}");

            // ===== Exercise 3: Phone Book =====
            // Collection: Dictionary<string, string> — key/value pairs, fast lookup by key
            Console.WriteLine("\n========== Exercise 3: Phone Book ==========\n");

            // Create Dictionary with 4 contacts
            Dictionary<string, string> phoneBook = new Dictionary<string, string>
            {
                { "Ahmed", "010-1234-5678" },
                { "Sara",  "011-2345-6789" },
                { "Ali",   "012-3456-7890" },
                { "Mona",  "015-4567-8901" }
            };

            // Add new contact using [] syntax
            phoneBook["Kareem"] = "010-9999-8888";
            Console.WriteLine("Added Kareem using [] syntax");

            // Try adding duplicate using .Add() — catch exception
            try
            {
                phoneBook.Add("Ahmed", "000-0000-0000");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\nAdd() Error: {ex.Message}");
            }

            // Try adding duplicate using .TryAdd()
            bool added = phoneBook.TryAdd("Sara", "111-1111-1111");
            Console.WriteLine($"\nTryAdd duplicate 'Sara': {(added ? "Succeeded" : "Failed - already exists")}");

            // Search for contact that doesn't exist
            bool exists = phoneBook.ContainsKey("Ziad");
            Console.WriteLine($"\nSearch 'Ziad': {(exists ? "Found" : "Not Found")}");

            // Get contact with fallback
            phoneBook.TryGetValue("Ziad", out string ziadPhone);
            Console.WriteLine($"Ziad's phone: {ziadPhone ?? "Not Found"}");

            // Print all Keys then all Values
            Console.WriteLine($"\nAll Names:  {string.Join(", ", phoneBook.Keys)}");
            Console.WriteLine($"All Phones: {string.Join(", ", phoneBook.Values)}");

            // ===== Exercise 4: Unique Email Validator =====
            // Collection: HashSet<string> — stores unique values only, O(1) lookup
            Console.WriteLine("\n========== Exercise 4: Email Validator ==========\n");

            // HashSet with case-insensitive comparer
            HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Add emails
            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");   // duplicate - ignored
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");    // duplicate - ignored

            Console.WriteLine($"Count: {emails.Count}");
            Console.WriteLine("Explanation: HashSet treats emails case-insensitively,");
            Console.WriteLine("so 'ahmed@test.com' and 'AHMED@test.com' are the same.\n");

            foreach (var email in emails)
                Console.WriteLine($"  {email}");

            // Set operations
            HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

            // UnionWith — كل العناصر من الاتنين
            HashSet<int> union = new HashSet<int>(setA);
            union.UnionWith(setB);
            Console.WriteLine($"\nUnion A|B:     {string.Join(", ", union)}");

            // IntersectWith — العناصر المشتركة بس
            HashSet<int> intersect = new HashSet<int>(setA);
            intersect.IntersectWith(setB);
            Console.WriteLine($"Intersect A&B: {string.Join(", ", intersect)}");

            // ExceptWith — عناصر A بدون عناصر B
            HashSet<int> except = new HashSet<int>(setA);
            except.ExceptWith(setB);
            Console.WriteLine($"Except A-B:    {string.Join(", ", except)}");

            // IsSubsetOf
            HashSet<int> small = new HashSet<int> { 1, 2 };
            Console.WriteLine($"\nIs {{1,2}} subset of SetA? {small.IsSubsetOf(setA)}");

            // ===== Exercise 5: Print Queue Simulator =====
            // Collection: Queue<string> — FIFO: First In, First Out
            Console.WriteLine("\n========== Exercise 5: Print Queue ==========\n");

            // Create Queue and enqueue 5 documents
            Queue<string> printQueue = new Queue<string>();
            printQueue.Enqueue("Report.pdf");
            printQueue.Enqueue("Invoice.pdf");
            printQueue.Enqueue("Letter.docx");
            printQueue.Enqueue("Resume.pdf");
            printQueue.Enqueue("Photo.jpg");

            // Print queue contents and Count
            Console.WriteLine("=== Print Queue ===");
            Console.WriteLine($"Count: {printQueue.Count}");
            Console.WriteLine($"Documents: {string.Join(", ", printQueue)}");

            // Peek — next to print without removing
            Console.WriteLine($"\nNext to print (Peek): {printQueue.Peek()}");

            // Dequeue each document
            Console.WriteLine("\n=== Processing Queue ===");
            while (printQueue.Count > 0)
            {
                string doc = printQueue.Dequeue();
                Console.WriteLine($"Printing: {doc}");
            }

            // TryDequeue on empty queue
            bool success = printQueue.TryDequeue(out string result);
            Console.WriteLine($"\nTryDequeue on empty queue: {(success ? result : "Failed - queue is empty")}");

            // ===== Exercise 6: Browser History (Undo) =====
            // Collection: Stack<string> — LIFO: Last In, First Out
            Console.WriteLine("\n========== Exercise 6: Browser History ==========\n");

            // Create Stack for browser history
            Stack<string> history = new Stack<string>();

            // Push 5 URLs
            history.Push("google.com");
            history.Push("github.com");
            history.Push("stackoverflow.com");
            history.Push("youtube.com");
            history.Push("claude.ai");

            // Peek current page
            Console.WriteLine($"Current page (Peek): {history.Peek()}");

            // Go back 3 times using Pop
            Console.WriteLine("\n=== Going Back 3 Times ===");
            for (int i = 0; i < 3; i++)
            {
                string left = history.Pop();
                Console.WriteLine($"Left: {left}");
            }

            // Current page after going back
            Console.WriteLine($"\nCurrent page now: {history.Peek()}");

            // Empty the stack then TryPop
            history.Pop(); // github.com
            history.Pop(); // google.com

            bool popped = history.TryPop(out string page);
            Console.WriteLine($"\nTryPop on empty stack: {(popped ? page : "Failed - stack is empty")}");
        }
    }
}