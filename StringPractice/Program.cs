using BenchmarkDotNet.Attributes;  
using BenchmarkDotNet.Running;     
using StringLibrary;               

namespace StringPractice
{
   
    public class BenchmarkTest
    {
        // Создаем объект класса с методами
        private StringClass stringClass = new StringClass();

        
        private string text = "У меня есть роза и еще одна роза";

        // Первый способ Replace
        [Benchmark] 
        public string ReplaceTest()
        {
            return stringClass.ReplaceMethod(text);
        }

        // Второй способ  цикл
        [Benchmark]
        public string LoopTest()
        {
            return stringClass.LoopMethod(text);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Запуск тестов
            BenchmarkRunner.Run<BenchmarkTest>();
        }
    }
}