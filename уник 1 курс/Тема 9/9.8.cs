using System;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using System.Globalization;
//задача9.8
class Program
{
    static void Main()
    {
        res();
    }
    static TimeSpan vv_time(string name)
    {
        //ф-ция для ввода и обработки времени в формате ЧЧ:ММ
        while (true)
        {
            Console.Write(name);
            string s=Console.ReadLine();
            if(TimeSpan.TryParseExact(s.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan news))
            {
                return news;
            }
            Console.WriteLine("Ошибка. Введите время в формате ЧЧ:ММ. ");
        }
    }
    static void res()
    {
        //для формирования и вывода результата
        TimeSpan start=vv_time("Введите время начала уроков в формате ЧЧ:ММ: ");
        TimeSpan finish=vv_time("Введите время конца уроков в формате ЧЧ:ММ: ");
        if (finish <= start)
        {
            Console.WriteLine("Ошибка: время окончания должно быть позже начала.");
            return;
        }
        var lessonLen  = TimeSpan.FromMinutes(45);
        var breakLen   = TimeSpan.FromMinutes(10);
        var lunchLen   = TimeSpan.FromMinutes(30);
        var lunchFrom  = TimeSpan.FromHours(13);
        var lunchTo    = TimeSpan.FromHours(14);
        TimeSpan current = start;
        bool lunchDone = false;
        int n=1;
        while(current<finish)
        {
            TimeSpan dlit=(finish-current)<lessonLen ? (finish-current): lessonLen;
            TimeSpan lessonEnd=current+dlit;
            Console.WriteLine($"урок: {n} | начало: {current:hh\\:mm} | конец: {lessonEnd:hh\\:mm}");
            n++;
            current=lessonEnd;
            if(current>=finish)
                break;
            if (!lunchDone && current>=lunchFrom && current<lunchTo)
            {
                current+=lunchLen;
                lunchDone=true;
            }
            else
                current+=breakLen;
        }
    }
}