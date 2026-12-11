using System;
using System.Collections.Generic;
using System.Linq;
//Задача 8.6
class Program
{
    static void Main()
    {
        int n=vv_ch("Введите количество элементов: ");
        List<int> mass=vv_mass("Введите элементы массива через пробел:  ", n);
        var (a,b)=vv_gr();
        res(a, b, mass);
    }
    static int vv_ch(string name)
    {
        //для ввода целого натурального числа с проверкой
        while (true)
        {
            Console.Write(name);
            string s=Console.ReadLine();
            if(int.TryParse(s, out int nn) && nn>0)
                return nn;
            Console.WriteLine("Ошибка. Введите натуральное число. ");
        }
    }
    static List<int> vv_mass(string name,int n)
    {
        //дляя ввода элементов маасива с проверкой
        while (true)
        {
            Console.Write(name);
            var parts=Console.ReadLine()?.Split(' ',StringSplitOptions.RemoveEmptyEntries);
            if(parts is {Length: >0} && parts.All(p=>int.TryParse(p, out _)) && parts.Length==n)
                return parts.Select(int.Parse).ToList();
            Console.WriteLine($"Ошибка. Введите последовательность из {n} целых чисел через пробел.");
       }
    }
    static int vv_int(string name)
    {
        //для ввода целого числа с проверкой
        while (true)
        {
            Console.Write(name);
            string s=Console.ReadLine();
            if (int.TryParse(s, out int nn))
                return nn;
            Console.WriteLine("Ошибка. Введите целое число.");
        }
    }
    static (int,int) vv_gr()
    {
       //для ввода границ диапазона с проверкой
       while (true)
        {
            int a=vv_int("Введите нижнюю границу диапазона: ");
            int b=vv_int("Введите верхнюю границу диапазона: ");
            if(a<=b)
                return (a,b);
            Console.WriteLine("Ошибка. Нижняя граница не должна превышать верхнюю. ");
        } 
    }
    static void res(int a,int b,List<int> mass)
    {
        //для формирования и вывода результата
        Console.WriteLine($"Исходный массив: {string.Join(", ", mass)}");
        var result=mass.Where(x=>(x>=a && x<=b)).ToList();
        if(!result.Any())
        {
            Console.WriteLine("Элементов, попадающих в диапазон, нет.");
            return;
        }
        Console.WriteLine($"Результирующий массив: {string.Join(", ",result)}");
        Console.WriteLine($"Количество элементов: {result.Count()}");
    }
}