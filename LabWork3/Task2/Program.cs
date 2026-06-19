using System;
using System.Threading;

class Program
{
    private static int sharedCounter = 0;
    private static readonly object lockObject = new object();

    static void Main(string[] args)
    {
        Thread thread1 = new Thread(IncrementCounter);
        Thread thread2 = new Thread(IncrementCounter);

        thread1.Start();
        thread2.Start();

        thread1.Join();
        thread2.Join();

        Console.WriteLine($"Финальное значение счетчика: {sharedCounter}");
    }

    static void IncrementCounter()
    {
        for (int i = 0; i < 1000; i++)
        {
            lock (lockObject)
            {
                sharedCounter++;
            }
        }
    }
}

