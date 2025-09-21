using System;
using System.Collections.Generic;
using System.IO;

namespace TaskManager;

class Program
{
    static List<string> tasks = new List<string>();
    static string filePath = "tasks.txt";

    static void AddTask()
    {
        Console.Clear();
        Console.WriteLine("Enter task description:");
        string task = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(task))
        {
            Console.WriteLine("Empty task not added.");
        }
        else
        {
            tasks.Add(task);
            Console.WriteLine($"\nTask '{task}' added.");
        }

        while (true)
        {
            Console.WriteLine("\nAdd another? (Y/N)");
            string again = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

            if (again == "Y")
            {
                Console.WriteLine("Enter task description:");
                task = Console.ReadLine() ?? "";
                if (string.IsNullOrWhiteSpace(task))
                    Console.WriteLine("Empty task not added.");
                else
                {
                    tasks.Add(task);
                    Console.WriteLine($"\nTask '{task}' added.");
                }
            }
            else if (again == "N")
            {
                Console.WriteLine("\nPress any key to return to the main menu...");
                Console.ReadKey(true);
                return; // back to Main loop
            }
            else
            {
                Console.WriteLine("Invalid choice. Please enter Y or N.");
            }
        }
    }

    static void ViewTasks()
    {
        Console.Clear();
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks available!");
        }
        else
        {
            Console.WriteLine("Tasks:\n");
            for (int i = 0; i < tasks.Count; i++)
                Console.WriteLine($"{i + 1}. {tasks[i]}");
        }

        Console.WriteLine("\nPress any key to return to the main menu...");
        Console.ReadKey(true);
        return;
    }

    static void DeleteTask()
    {
        Console.Clear();
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks available!");
            Console.WriteLine("\nPress any key to return to the main menu...");
            Console.ReadKey(true);
            return;
        }

        Console.WriteLine("Tasks:\n");
        for (int i = 0; i < tasks.Count; i++)
            Console.WriteLine($"{i + 1}. {tasks[i]}");

        Console.WriteLine("\nEnter the number of the task to delete:");
        string raw = Console.ReadLine() ?? "";
        if (int.TryParse(raw, out int taskNumber) && taskNumber >= 1 && taskNumber <= tasks.Count)
        {
            string removed = tasks[taskNumber - 1];
            tasks.RemoveAt(taskNumber - 1);
            Console.WriteLine($"\nTask '{removed}' deleted.");
        }
        else
        {
            Console.WriteLine("\nInvalid task number.");
        }

        Console.WriteLine("\nPress any key to return to the main menu...");
        Console.ReadKey(true);
        return;
    }

    static void SaveTasks()
    {
        try
        {
            File.WriteAllLines(filePath, tasks);
            Console.WriteLine("\nYour tasks have been saved.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nFailed to save tasks: {ex.Message}");
        }

        Console.WriteLine("\nPress any key to return to the main menu...");
        Console.ReadKey(true);
        return;
    }

    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Task Manager");
            Console.WriteLine(new string('=', 40));
            Console.WriteLine("1. Add Task");
            Console.WriteLine("2. View Tasks");
            Console.WriteLine("3. Delete Task");
            Console.WriteLine("4. Save");
            Console.WriteLine("5. Exit");
            Console.Write("\nChoose an option: ");

            string choice = (Console.ReadLine() ?? "").Trim();

            if (choice == "1") AddTask();
            else if (choice == "2") ViewTasks();
            else if (choice == "3") DeleteTask();
            else if (choice == "4") SaveTasks();
            else if (choice == "5") Environment.Exit(0);
            else
            {
                Console.WriteLine("\nInvalid option. Press any key to try again...");
                Console.ReadKey(true);
            }
        }
    }
}