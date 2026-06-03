using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Разработать интерфейс ISeries генерации ряда чисел. Интерфейс содержит следующие элементы:

                метод void SetStart(int x) - устанавливает начальное значение
                метод int GetNext() - возвращает следующее число ряда
                метод void Reset() - выполняет сброс к начальному значению
            Разработать классы ArithProgression и GeomProgression, 
            которые реализуют интерфейс ISeries. В классах реализовать методы интерфейса 
            в соответствии с логикой арифметической и геометрической прогрессии соответственно.*/
            Random random = new Random();
            int value = random.Next(1, 10);
            int progress = random.Next(1, 5);
            ArithProgression arith = new ArithProgression();
            arith.SetStart(value);
            arith.SetStep(progress);
            Console.WriteLine($"Программа показывает арифметическую прогрессию числа {value} с шагом {progress}.");
            Console.WriteLine(value); //начальное значение
            for (int i = 1; i < 5; i++) //проверка GetNext через цикл for 4 раза
            {
                Console.WriteLine(arith.GetNext());
            }
            arith.Reset(); //проверка Reset
            Console.WriteLine("Повторная проверка:");
            Console.WriteLine(value); //начальное значение
            for (int i = 1; i < 5; i++) //повторная проверка GetNext через цикл for 4 раза
            {
                Console.WriteLine(arith.GetNext());
            }
            Console.WriteLine($"Теперь программа покажет геометрическую прогрессию числа {value} со знаменателем {progress}.\nНажмите на любую клавишу клавиатуры, чтобы продолжить.");
            Console.ReadKey();
            GeomProgression geom = new GeomProgression();
            geom.SetStart(value);
            geom.SetDenominator(progress);
            Console.WriteLine(value); //начальное значение
            for (int i = 1; i < 5; i++) //проверка GetNext через цикл for 4 раза
            {
                Console.WriteLine(geom.GetNext());
            }
            geom.Reset();//проверка Reset
            Console.WriteLine("Повторная проверка:");
            Console.WriteLine(value); //начальное значение
            for (int i = 1; i < 5; i++) //проверка GetNext через цикл for 4 раза
            {
                Console.WriteLine(geom.GetNext());
            }
            Console.WriteLine("Спасибо за внимание! Нажмите любую клавишу клавиатуры для завершения!");
            Console.ReadKey();
        }
    }
}
