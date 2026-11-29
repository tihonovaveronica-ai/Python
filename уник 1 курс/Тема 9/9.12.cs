using System;
using System.Collections.Specialized;
using Microsoft.VisualBasic;
using System.Globalization;
//задача 9.12
class Program
{
    static void Main()
    {
        res();
    }
    static DateTime vv_datetime(string name)
    {
        while (true)
        {
            Console.Write(name);
            string s=Console.ReadLine();
            if(s!= null && DateTime.TryParseExact(s.Trim(),"dd.MM.yyyy HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None, out DateTime dt))
                return dt;
            Console.WriteLine("Ошибка. Введите дату и время в формате ДД.ММ.ГГГГ ЧЧ:ММ.");
        }
    }
    static void res()
    {
        DateTime dt=vv_datetime("Введите дату и время (ДД.ММ.ГГГГ ЧЧ:ММ): ");
        TimeSpan? start = null, finish = null;
        switch(dt.DayOfWeek)
        {
            case DayOfWeek.Monday:
                break;
            case DayOfWeek.Tuesday:
            case DayOfWeek.Wednesday:
            case DayOfWeek.Thursday:
            case DayOfWeek.Friday:
                start=new TimeSpan(9,0,0);
                finish=new TimeSpan(21,0,0);
                break;
             case DayOfWeek.Saturday:
                start=new TimeSpan(10, 0, 0);
                finish=new TimeSpan(21, 0, 0);
                break;
            case DayOfWeek.Sunday:
                start=new TimeSpan(10, 0, 0);
                finish=new TimeSpan(18, 0, 0);
                break; 
        }
        if(start==null || finish==null)
        {
            Console.WriteLine("Музей не работает");
            return;
        }
        TimeSpan timen=dt.TimeOfDay;
        if(timen>=finish.Value || timen<start.Value)
        {
            Console.WriteLine("Музей не работает");
            return;
        }
        TimeSpan close=finish.Value-timen;
        Console.WriteLine($"До конца работы музея осталось {close:hh\\:mm}");
    }
}