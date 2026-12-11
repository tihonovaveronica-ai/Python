using System;
using System.Collections.Generic;
using System.Linq;
//Задача 8.2
class Program
{
    static void Main()
    {
      int n=vv_ch("Введите количество элементов: ");
      List<double> mass=vv_mass("Введите элементы массива через пробел:  ", n);
      res(mass);
    }
    static int vv_ch(string name)
    {
        //для ввода целого числа с проверкой
        while (true)
        {
            Console.Write(name);
            string s=Console.ReadLine();
            if(int.TryParse(s, out int nn) && nn>0)
                return nn;
            Console.WriteLine("Ошибка. Введите натуральное число. ");
        }
    }
    static List<double> vv_mass(string name,int n)
    {
        //дляя ввода элементов маасива с проверкой
        while (true)
        {
            Console.Write(name);
            var parts=Console.ReadLine()?.Split(' ',StringSplitOptions.RemoveEmptyEntries);
            if(parts is {Length: >0} && parts.All(p=>double.TryParse(p, out _)) && parts.Length==n)
                return parts.Select(double.Parse).ToList();
            Console.WriteLine($"Ошибка. Введите последовательность из {n} чисел через пробел.");
       }
    }
    static bool proverka(double x)=>x>=0 && Math.Sqrt(x)%1.0==0 && Math.Sqrt(x)%2.0==0;  //проверка является ли квадратом четного числа
    static void res(List<double> mass)
    {
        //для формирования и вывода результата
        Console.WriteLine($"Исходный массив: {string.Join(", ", mass)}");
        var selected = mass.Where(proverka).ToList();
        var sum_count=selected.Aggregate(
            seed:(summ: 0.0, countt: 0),
            func:(acc, x) => (acc.summ+x, acc.countt+1));
        if (sum_count.countt==0)
        {
            Console.WriteLine("Подходящих элементов нет.");
            return;
        }
        Console.WriteLine($"Количество элементов: {sum_count.countt}");
        Console.WriteLine($"Сумма элементов: {sum_count.summ}");
        Console.WriteLine($"Подходящие элементы: {string.Join(", ", selected)}");
    }
}