using System;
using Microsoft.VisualBasic;
using System.Collections.Generic;
//Задача 7.16
class Program
{
    static void Main()
    {
        int n=vv_ch("Введите кол-во строк: ");
        res(n);
    }
    static int vv_ch(string name)
    {
        //ф-ция для ввода натурального числа с проверкой
        while (true)
        {
            Console.Write(name);
            string s=Console.ReadLine();
            if(int.TryParse(s,out int nn) && nn>0)
                return nn;
            Console.WriteLine("Ошибка. Введите целое число больше 0.");
        }
    }
    static List<string> vv_str(int n)
    {
        //ф-ция для воода строк(без учета пустой)
        List<string> stroki=new List<string>();
        for(int i=0; i<n; i++)
        {
            while (true)
            {
                Console.Write($"Введите {i+1} строку: ");
                string? s=Console.ReadLine();
                if(!string.IsNullOrEmpty(s))
                {
                    stroki.Add(s);
                    break;
                }
                Console.WriteLine("Ошибка. Введена пустая строка");
            }
        }
        return stroki;
    }
    static void res(int n)
    {
       //ф-ция для формирования и вывода результата
       var stroki=vv_str(n);
       Console.WriteLine("Подходящие строки: ");
       int num=0, res=0;
       foreach(string s in stroki)
        {
            num++;
            var chisla=new List<int>();
            foreach(char c in s)
                if (char.IsDigit(c))
                    chisla.Add(c - '0');
            if(chisla.Count>0)
            {
                bool vozrast = chisla.Zip(chisla.Skip(1), (a, b) => a >= b).All(x => x==true);
                bool ubiva = chisla.Zip(chisla.Skip(1), (a, b) => a <= b).All(x => x==true);
                if(vozrast || ubiva)
                {
                    Console.WriteLine($"Строка {num}: {s}");
                    res++;
                }
            }
        }
        if (res==0)
            Console.WriteLine("Подходящих строк нет.");
    }
}