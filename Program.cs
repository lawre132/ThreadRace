using System.Security.Cryptography;

namespace threadRace
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Read, Set Go...");
            int t1Location = 0;
            int t2Location = 0;
            int t3Location = 0;
            int t4Location = 0;
            int t5Location = 0;
            bool racing = true;

            //Creating Threads
            Thread t1 = new Thread(delegate ()
            {
                Thread.CurrentThread.Name = "Horse";
                for (int i = 0; i < 100; i++)
                {
                    if (racing)
                        MoveIt(ref t1Location, ref racing);
                }

            });
            Thread t2 = new Thread(delegate ()
            {
                Thread.CurrentThread.Name = "Road Runner";
                for (int i = 0; i < 100; i++)
                {
                    if (racing)
                        MoveIt(ref t2Location, ref racing);
                }

            });
            Thread t3 = new Thread(delegate ()
            {
                Thread.CurrentThread.Name = "Zebra";
                for (int i = 0; i < 100; i++)
                {
                    if (racing)
                        MoveIt(ref t3Location, ref racing);
                }

            });
            Thread t4 = new Thread(delegate ()
            {
                Thread.CurrentThread.Name = "Pronghorn";
                for (int i = 0; i < 100; i++)
                {
                    if (racing)
                        MoveIt(ref t4Location, ref racing);
                }

            });
            Thread t5 = new Thread(delegate ()
            {
                Thread.CurrentThread.Name = "Deer";
                for (int i = 0; i < 100; i++)
                {
                    if (racing)
                        MoveIt(ref t5Location, ref racing);
                }

            });

            t1.Priority = ThreadPriority.AboveNormal;

            //Executing the methods
            t1.Start();
            t2.Start();
            t3.Start();
            t4.Start();
            t5.Start();
            Console.WriteLine("Race has ended");
        }
        static void MoveIt(ref int location, ref bool racing)
        {
            location++;
            Console.WriteLine($"{Thread.CurrentThread.Name} location={location}");
            if (location >= 100)
            {
                Console.WriteLine($"{Thread.CurrentThread.Name} is the winner");
                racing = false;
                return;
            }
        }

    }
}