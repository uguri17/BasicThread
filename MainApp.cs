using System;
using System.Threading;

namespace BasicThread
{
    class MainApp
    {
        static void DoSomething()
        {
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"DoSomething: {i}");
                Thread.Sleep(10);
            }
        }
                
        static void Main(string[] args)
        {
            Thread th1 = new Thread(new ThreadStart(DoSomething));

            Console.WriteLine("Starting thread");
            th1.Start(); // th1 인스턴스에 들어있는 스레드 실행 시작
            
            for (int i = 0; i < 5; i++)
            {
                // th1.Join(); // th1 스레드 종료 대기 // th1 스레드 종료될 때 까지 주체 스레드 차단
                Console.WriteLine($"Main: {i}");
                Thread.Sleep(10);                
            }
            
            Console.WriteLine("Wating until thread stops...");
            th1.Join(); // th1 스레드 종료 대기 // th1 스레드 종료될 때 까지 주체 스레드 차단
            Console.WriteLine("Finished");
        }
    }
}