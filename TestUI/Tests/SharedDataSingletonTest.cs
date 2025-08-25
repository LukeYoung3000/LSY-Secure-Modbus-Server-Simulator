using LSY.Utilities;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestUI.Tests
{
    internal class SharedDataSingletonTest
    {
        // Shared object
        static private SharedDataSingleton<ImmutableList<byte>> sharedDataSingleton = SharedDataSingleton<ImmutableList<byte>>.Instance;

        // Flag to break loops and exit the program
        static private bool breakAllWhileLoops = false;

        static public async Task Main()
        {

            // Initialize data in the shared object, the data will be a byte list of length 50.
            // where each element is = 10
            List<byte> inital_bytes = Enumerable.Repeat(10, 50).ToList().Select(i => (byte)i).ToList();
            sharedDataSingleton.Set(ImmutableList.CreateRange(inital_bytes));

            // Start two tasks that edit the list
            Task task1 = Task.Run(() => EditListLoop("Task 1"));
            Task task2 = Task.Run(() => EditListLoop("Task 2"));
            await PrintListLoop();

            // Await both (will never complete since loops are infinite)
            await Task.WhenAll(task1, task2);
        }

        static private void EditListLoop(string name)
        {
            while (breakAllWhileLoops == false)
            {

                // <Question> dose each task thread get a separate copy of these local vars?

                int range = 0;
                int number = 0;

                if (name == "Task 1")
                {
                    range = 20;
                    number = 20;
                }
                else
                {
                    range = 30;
                    number = 30;
                }

                List<byte> update_bytes = Enumerable.Repeat(number, range).ToList().Select(i => (byte)i).ToList();
                sharedDataSingleton.Set(ImmutableList.CreateRange(update_bytes));

                Task.Delay(10).Wait(); // prevent CPU spin (synchronous wait)
            }
        }

        static async Task PrintListLoop()
        {
            while (breakAllWhileLoops == false)
            {
                // Print the list
                Console.WriteLine(string.Join(",", sharedDataSingleton.Get()));
                Console.WriteLine("Press any key to re print the list or 'E' to exit");
                string? line = await Console.In.ReadLineAsync();

                if (line == "E")
                    breakAllWhileLoops = true;
            }
        }


    }
}
