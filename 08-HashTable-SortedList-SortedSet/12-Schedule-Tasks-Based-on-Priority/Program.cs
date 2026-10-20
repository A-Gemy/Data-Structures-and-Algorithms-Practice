using System;
using System.Collections.Generic;

namespace Schedule_Tasks_Based_on_Priority
{
    class Task : IComparable<Task>
    {
        public string Description { get; set; }
        public int Priority { get; set; }

        public int CompareTo(Task other)
        {
            // returns a negative number if this task has a higher priority than the other task
            int result =  Priority.CompareTo(other.Priority);
            
            if (result == 0)
            {
                // Compare if the priority is the same, then compare the description
                result = Description.CompareTo(other.Description);
            }

            return result;
        }
    }

    class Program
    {
        static void Main()
        {
            SortedSet<Task> tasks = new SortedSet<Task>
            {
                new Task { Priority = 2, Description = "Write report" },
                new Task { Priority = 1, Description = "Fix critical bug" },
                new Task { Priority = 3, Description = "Team meeting" }
            };

            tasks.Add(new Task { Priority = 1, Description = "Fix critical bug" });         // Duplicate, will not be added
            tasks.Add(new Task { Priority = 3, Description = "Review pull request" });      // Same priority as "Team meeting", but different description, will be added
            tasks.Add(new Task { Priority = 4, Description = "Update documentation" });

            Console.WriteLine("Tasks in priority order:\n");
            foreach (var task in tasks)
            {
                Console.WriteLine($"Priority: {task.Priority}, Task: {task.Description}");
            }


            Console.ReadKey();
        }
    }
}
