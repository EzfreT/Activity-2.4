using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_2._4
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Stack<string> job = new Stack<string>();

            while (true)
            {
                Console.WriteLine("===== JOB SCHEDULING =====");
                Console.WriteLine(" [1] NEW JOB ");
                Console.WriteLine(" [2] FINISH JOB ");
                Console.WriteLine(" [3] SEARCH JOB ");
                Console.WriteLine(" [4] CURRENT JOB ");
                Console.WriteLine(" [5] DISPLAY ALL JOB ");
                Console.WriteLine(" [6] COUNT JOBS ");
                Console.WriteLine(" [7] EXIT ");

                Console.Write(" Enter Choice : ");

                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 1)
                {
                    Console.Write(" Enter Job : ");
            
                    string newJob = Console.ReadLine();
                    job.Push(newJob);
                    Console.WriteLine(" Job " + newJob + " added.");
                }
                else if (choice == 2)
                {
                    Console.WriteLine("Enter job to be Cleared");
                    string finishedJob = Console.ReadLine();
                    job.Pop();
                    Console.WriteLine(" Job " + finishedJob + " finished.");
                }
                else if (choice == 3)
                {
                    Console.Write("Search Job");
                    string searchJob = Console.ReadLine();
                    if (job.Contains(searchJob))
                    {
                        Console.WriteLine(" Job " + searchJob + " found.");
                    }
                    else
                    {
                        Console.WriteLine(" Job " + searchJob + " not found.");
                    }
                }
                else if (choice == 4)
                {
                    if (job.Count > 0)
                    {
                        Console.WriteLine(" Current Job: " + job.Peek());
                    }
                    else
                    {
                        Console.WriteLine(" No current job.");
                    }
                }
                else if (choice == 5)
                {
                    if (job.Count > 0)
                    {
                        Console.WriteLine("All jobs : ");
                        foreach (var item in job)
                        {
                            Console.WriteLine(item);
                        }
                    }
                    else
                    {
                        {
                            Console.WriteLine(" No jobs to display.");
                        }
                    }
                }
                else if (choice == 6)
                {
                    Console.WriteLine(" Total Jobs: " + job.Count);
                }
                else if (choice == 7)
                {
                    return;
                }
            }
        }
    }
}
