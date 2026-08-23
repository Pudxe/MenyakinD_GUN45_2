using System;
using System.Collections.Generic;

namespace HomeWork
{
    internal class Program
    {
        private class ListTask
        {
            private readonly List<string> _listOfStrings;

            public ListTask()
            {
                _listOfStrings = new List<string> { "First", "Second", "Third" };
            }

            public void TaskLoop()
            {
                Console.WriteLine("Current list: " + string.Join(", ", _listOfStrings));

                Console.WriteLine("Enter a new string to add to the list:");
                string newString = Console.ReadLine();
                _listOfStrings.Add(newString);
                Console.WriteLine("Updated list: " + string.Join(", ", _listOfStrings));

                Console.WriteLine("Enter another string to insert in the middle of the list:");
                string middleString = Console.ReadLine();
                _listOfStrings.Insert(_listOfStrings.Count / 2, middleString);
                Console.WriteLine("Final list: " + string.Join(", ", _listOfStrings));

                Console.WriteLine("Type '--exit' to terminate the task.");
            }
        }

        private class DictionaryTask
        {
            private readonly Dictionary<string, int> _grades;

            public DictionaryTask()
            {
                _grades = new Dictionary<string, int>();
            }

            public void TaskLoop()
            {
                while (true)
                {
                    Console.WriteLine("Enter student name:");
                    string name = Console.ReadLine();

                    Console.WriteLine("Enter student grade (2-5):");
                    if (int.TryParse(Console.ReadLine(), out int grade) && grade >= 2 && grade <= 5)
                    {
                        _grades[name] = grade;
                        Console.WriteLine("Grade added.");
                    }
                    else
                    {
                        Console.WriteLine("Invalid grade. Please enter a grade between 2 and 5.");
                        continue;
                    }

                    Console.WriteLine("Enter a student's name to retrieve their grade:");
                    string queryName = Console.ReadLine();
                    if (_grades.TryGetValue(queryName, out int retrievedGrade))
                    {
                        Console.WriteLine($"{queryName}'s grade: {retrievedGrade}");
                    }
                    else
                    {
                        Console.WriteLine($"Student '{queryName}' does not exist.");
                    }

                    Console.WriteLine("Type '--exit' to terminate the task.");
                    if (Console.ReadLine() == "--exit") break;
                }
            }
        }

        private class LinkedListTask
        {
            private class Node
            {
                public string Data;
                public Node Next;
                public Node Prev;

                public Node(string data)
                {
                    Data = data;
                    Next = null;
                    Prev = null;
                }
            }

            private Node head;

            public void TaskLoop()
            {
                Console.WriteLine("Enter 3 to 6 elements to add to the linked list:");
                List<string> elements = new List<string>();
                for (int i = 0; i < 6; i++)
                {
                    string input = Console.ReadLine();
                    if (input == "" && i >= 3) break; // Allow breaking input if at least 3 elements  
                    elements.Add(input);
                }

                foreach (var element in elements)
                {
                    AddToEnd(element);
                }

                Console.WriteLine("Linked list in direct order:");
                PrintForward();

                Console.WriteLine("Linked list in reverse order:");
                PrintBackward();

                Console.WriteLine("Type '--exit' to terminate the task.");
                Console.ReadLine(); // Wait for user input to exit  
            }

            private void AddToEnd(string data)
            {
                var newNode = new Node(data);
                if (head == null)
                {
                    head = newNode;
                    return;
                }

                Node temp = head;
                while (temp.Next != null)
                {
                    temp = temp.Next;
                }

                temp.Next = newNode;
                newNode.Prev = temp;
            }

            private void PrintForward()
            {
                Node temp = head;
                while (temp != null)
                {
                    Console.Write(temp.Data + " ");
                    temp = temp.Next;
                }
                Console.WriteLine();
            }

            private void PrintBackward()
            {
                Node temp = head;
                if (temp == null) return;

                while (temp.Next != null)
                {
                    temp = temp.Next;
                }

                while (temp != null)
                {
                    Console.Write(temp.Data + " ");
                    temp = temp.Prev;
                }
                Console.WriteLine();
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter 1, 2, or 3 to check task 1, 2, or 3:");
            if (int.TryParse(Console.ReadLine(), out int task))
            {
                switch (task)
                {
                    case 1:
                        CheckTaskFirst();
                        break;
                    case 2:
                        CheckTaskSecond();
                        break;
                    case 3:
                        CheckTaskThird();
                        break;
                    default:
                        Console.WriteLine("Invalid task number!");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a number.");
            }
        }

        private static void CheckTaskFirst()
        {
            var listTask = new ListTask();
            listTask.TaskLoop();
        }

        private static void CheckTaskSecond()
        {
            var dictionaryTask = new DictionaryTask();
            dictionaryTask.TaskLoop();
        }

        private static void CheckTaskThird()
        {
            var linkedListTask = new LinkedListTask();
            linkedListTask.TaskLoop();
        }
    }
}