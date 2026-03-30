using System.Diagnostics;
using System.Reflection;

namespace G_Net_34_ADV03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1: Student Grade Manager
            //1. Create a List of integers representing student grades 
            //List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

            //2.Print the collection, Count, first and last grade
            //ConsoleHelper.PrintHeader("Initial State");
            //ConsoleHelper.PrintList("All Grades", grades);
            //ConsoleHelper.PrintValue("Count", grades.Count);

            //3. Sort the grades and print the sorted list
            //ConsoleHelper.PrintHeader("Sorting");
            //grades.Sort();
            //ConsoleHelper.PrintList("Sorted Grades", grades);

            //4.Get the first grade above 90
            //ConsoleHelper.PrintHeader("first grade above 90");
            //int firstAbove = grades.Find(g => g > 90);
            //ConsoleHelper.PrintValue("First grade above ", firstAbove);

            //5.Get all grades below 75 (failing grades)
            //ConsoleHelper.PrintHeader("failing");
            //int failing= grades.Find(g => g < 75);
            //ConsoleHelper.PrintValue("First failing grade (below 75)", failing);

            //6.Remove all failing grades (below 75)
            //ConsoleHelper.PrintHeader("Remove all failing grades (75)");
            //grades.RemoveAll(g => g < 75);
            //ConsoleHelper.PrintList("Grades after removing failing", grades);

            //7.Check if there is a perfect score (100)
            //ConsoleHelper.PrintHeader("grade equals 100");
            //bool hasPerfectScore = grades.Exists(g => g == 100);
            //ConsoleHelper.PrintValue("Is there a perfect score (100)?", hasPerfectScore);

            //8.Format the grades as strings and print them
            //ConsoleHelper.PrintHeader("Formatted Grades");
            //List<string> formattedGrades = grades.Select(g => $"Grade: {g}").ToList();
            //ConsoleHelper.PrintFormatted(formattedGrades);

            #endregion

            #region Exercise 2: Leaderboard
            //SortedList<int, string> leaderboard = new SortedList<int, string>();

            //leaderboard.Add(500, "Ahmed");
            //leaderboard.Add(200, "Sara");
            //leaderboard.Add(800, "Ali");
            //leaderboard.Add(350, "Mona");

            //ConsoleHelper.PrintHeader("--- Leaderboard (Sorted by Score) ---");

            //foreach (var entry in leaderboard)
            //{
            //    Console.WriteLine($"Score: {entry.Key}, Player: {entry.Value}");
            //}



            //int firstkeyandvalue = leaderboard.Keys[0];
            //ConsoleHelper.PrintHeader("---first key and first value---");
            //ConsoleHelper.PrintValue("First Key", firstkeyandvalue);
            //ConsoleHelper.PrintValue("First Value", leaderboard.Values[0]);

            //bool hasScore = leaderboard.ContainsKey(500);
            //ConsoleHelper.PrintHeader("---Check for Score---");
            //ConsoleHelper.PrintValue("Is there a score of 500?", hasScore);


            //if (leaderboard.TryGetValue(999, out string player999))
            //{
            //    ConsoleHelper.PrintValue("Player with score 999", player999);
            //}
            //else
            //{
            //    ConsoleHelper.PrintValue("Player with score 999", "Not found");
            //}

            //int removedScore = 200;
            //bool removed = leaderboard.Remove(removedScore);
            //ConsoleHelper.PrintHeader("---Remove Score---");
            //ConsoleHelper.PrintValue($"Removing score {removedScore}", removed ? "Success" : "Failed");

            //ConsoleHelper.PrintHeader("---Updated Leaderboard---");
            //foreach (var entry in leaderboard)
            //{
            //    Console.WriteLine($"Score: {entry.Key}, Player: {entry.Value}");
            //}


            #endregion

            #region Exercise 3: Phone Book
            //Dictionary<string, string> phoneBook = new Dictionary<string, string>
            //{
            //    { "Ahmed", "010111" },
            //    { "Sara", "012222" },
            //    { "Ali", "015555" },
            //    { "Mona", "011333" }
            //};

            //ConsoleHelper.PrintHeader("--- Phone Book ---");
            //foreach (var entry in phoneBook)
            //{
            //    Console.WriteLine($"Name: {entry.Key}, Phone: {entry.Value}");
            //}




            //phoneBook ["Sara"] = "012999";

            //ConsoleHelper.PrintHeader("--- Updated Phone Book ---");
            //foreach (var entry in phoneBook)
            //{
            //    Console.WriteLine($"Name: {entry.Key}, Phone: {entry.Value}");
            //}




            //ConsoleHelper.PrintHeader("--- Attempt to Add Duplicate Key ---");
            //try
            //{
            //    Console.WriteLine("\n--- Trying .Add() with duplicate ---");
            //    phoneBook.Add("Ahmed", "010000");
            //}
            //catch (ArgumentException ex)
            //{
            //    Console.WriteLine($"Error Caught: {ex.Message}");
            //}


            //bool tryAdd = phoneBook.TryAdd("Sara", "012000"); 
            //ConsoleHelper.PrintHeader("--- TryAdd Method ---");
            //ConsoleHelper.PrintValue("Trying to add Sara again", tryAdd ? "Success" : "Failed");


            //tryAdd = phoneBook.TryAdd("Gerges", "010000");
            //ConsoleHelper.PrintValue("Trying to add Gerges", tryAdd ? "Success" : "Failed");

            //ConsoleHelper.PrintHeader("--- Search for a contact that doesn't exist ---");
            //bool exists = phoneBook.ContainsKey("Omar");
            //Console.WriteLine($"Does 'Omar' exist? {exists}");

            //ConsoleHelper.PrintHeader("--- Get a contact with a fallback \"Not Found\" ---");
            //string searchName = "Hassan";
            //string phoneNumber = phoneBook.GetValueOrDefault(searchName, "Not Found");
            //Console.WriteLine($"Phone for '{searchName}': {phoneNumber}");


            //ConsoleHelper.PrintAllNumbers(phoneBook);


            #endregion

            #region Exercise 4: Unique Email Validator

            //// 1. Create HashSet with case-insensitive comparer
            //HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            //// 2. Add emails (Notice the casing)
            //emails.Add("ahmed@test.com");
            //emails.Add("AHMED@test.com"); 
            //emails.Add("sara@test.com");
            //emails.Add("Sara@Test.Com");

            //// 3. Print Count and Explain
            //Console.WriteLine($"Total Unique Emails: {emails.Count}");

            //Console.WriteLine("Stored Emails: " + string.Join(", ", emails));

            //Console.WriteLine("\n" + new string('=', 40) + "\n");

            //// Explain:
            //// 1. Case-Insensitive Comparer:
            //// We used (StringComparer.OrdinalIgnoreCase) when defining the HashSet,
            //// and this makes it treat uppercase letters and lowercase letters as equal.

            //// 2. Uniqueness:
            //// HashSet by nature does not allow storing the same element twice.
            //// Therefore, "ahmed@test.com" and "AHMED@test.com" are considered a single element only.

            //// 3. Final Count:
            //// Although we performed 4 Add operations, the Count will be only 2,
            //// because the added emails were two copies of "Ahmed" and two copies of "Sara".

            //// 4. Set Operations (A & B)
            //HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            //HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

            //// --- IntersectWith 
            //HashSet<int> intersectResult = new HashSet<int>(setA);
            //intersectResult.IntersectWith(setB);
            //Console.WriteLine("IntersectWith (Common): " + string.Join(",", intersectResult)); 

            //// --- ExceptWith 
            //HashSet<int> exceptResult = new HashSet<int>(setA);
            //exceptResult.ExceptWith(setB);
            //Console.WriteLine("ExceptWith (In A not B): " + string.Join(",", exceptResult));

            //// --- UnionWith 
            //HashSet<int> unionResult = new HashSet<int>(setA);
            //unionResult.UnionWith(setB);
            //Console.WriteLine("UnionWith (All Unique): " + string.Join(",", unionResult)); 

            //// 5. IsSubsetOf
            //HashSet<int> subSet = new HashSet<int> { 1, 2 };
            //bool isSubset = subSet.IsSubsetOf(setA);
            //Console.WriteLine($"\nIs {{1, 2}} a subset of Set A? {isSubset}"); 

            #endregion

            #region Exercise 5: Print Queue Simulator

            //// 1. Create a Queue and Enqueue 5 documents
            //Queue<string> printerQueue = new Queue<string>();
            //printerQueue.Enqueue("Report.pdf");
            //printerQueue.Enqueue("Invoice.pdf");
            //printerQueue.Enqueue("Letter.docx");
            //printerQueue.Enqueue("Resume.pdf");
            //printerQueue.Enqueue("Photo.jpg");

            //// 2. Print the queue contents and Count
            //Console.WriteLine($"--- Printer Queue Status ---");
            //Console.WriteLine($"Total Documents in Queue: {printerQueue.Count}");
            //Console.WriteLine("Current Queue: " + string.Join(" -> ", printerQueue));

            //// 3. Use Peek to see what's next

            //string nextToPrint = printerQueue.Peek();
            //Console.WriteLine($"\nNext document to print (Peek): {nextToPrint}");

            //// 4. Process the queue: Dequeue each document
            //Console.WriteLine("\n--- Starting Print Job ---");
            //while (printerQueue.Count > 0)
            //{

            //    string currentDoc = printerQueue.Dequeue();
            //    Console.WriteLine($"Printing: [{currentDoc}]... Done.");
            //}

            //// 5. Try TryDequeue on the empty queue

            //bool success = printerQueue.TryDequeue(out string emptyDoc);

            //Console.WriteLine("\n--- Final Check ---");
            //Console.WriteLine($"TryDequeue result on empty queue: {success}");
            //Console.WriteLine($"Resulting Document: {(success ? emptyDoc : "NONE")}");
            #endregion

            #region Exercise 6: Browser History (Undo)
            // 1. Create a Stack for browser history
            Stack<string> browserHistory = new Stack<string>();

            // 2. Push 5 URLs
            browserHistory.Push("google.com");
            browserHistory.Push("github.com");
            browserHistory.Push("stackoverflow.com");
            browserHistory.Push("youtube.com");
            browserHistory.Push("claude.ai");

            // 3. Use Peek to see the current page (top of stack)
            Console.WriteLine($"Current Page (Peek): {browserHistory.Peek()}");
            Console.WriteLine($"Total pages in history: {browserHistory.Count}");

            // 4. Press "back" 3 times using Pop
            Console.WriteLine("\n--- Pressing BACK 3 times ---");
            for (int i = 1; i <= 3; i++)
            {
                string leftPage = browserHistory.Pop();
                Console.WriteLine($"Leaving: {leftPage}");
            }

            // 5. Print the current page after going back
            Console.WriteLine($"\nNow you are at: {browserHistory.Peek()}");

            // 6. Try TryPop on an empty stack
            browserHistory.Pop(); 
            browserHistory.Pop(); 

            
            bool canPop = browserHistory.TryPop(out string poppedPage);

            Console.WriteLine("\n--- Empty Stack Test ---");
            Console.WriteLine($"Can we go back more? {canPop}");
            Console.WriteLine($"Page retrieved: {(canPop ? poppedPage : "None (History is empty)")}");

            #endregion
        }
    }
}
