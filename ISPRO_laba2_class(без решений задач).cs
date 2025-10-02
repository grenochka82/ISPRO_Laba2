using System;
using System.Runtime.CompilerServices;
namespace Program {
    class Program {
        static void Main(string[] args) {
            //double a= 10;
            //double b = 3;
            //double c = a / b;
            //Console.WriteLine(c);
            //double x = 10.0 / 3; // если нет .0 будет целое число 
            //Console.WriteLine(x);
            //int x1 = 4;
            //int y1 = ++x1;
            //Console.WriteLine( $"x1- {x1}, y1- {y1}");// интермент???? возвращаем и устанавиливаем 
            //int x2 = 4;
            //int y2 = x2++;
            //Console.WriteLine($"x2- {x2}, y2- {y2}");// установили и вернули изза ++
            //int x = 1;
            //Console.WriteLine( x++ + ++x);// x=1, другой х=3, будет 4 
            //Console.WriteLine( 10/5*2);
            //decimal a = 0.1m; // m  для чего-то надо, узнать!!!!!!!!!!!
            //decimal b = 0.2m;
            //decimal c = a + b;
            //decimal d = 0.3m;
            //Console.WriteLine( c==d);// выводит тру, а не волс тк децимал "более точный"
            //логические операции 
            //bool x1 = (5 > 10)| (4<5);// логчиеское или | , & логическое и, && или || если первое условие фолс, то дальше не будет вычислять, иначе дальше идут вычисления 
            //Console.WriteLine( x1);
            /////////////////////////////
            double num = 313.213123123;
            //Console.WriteLine( $"{num:F3}"); //f3 щк f2   количество знаков после запятой 
            //Console.WriteLine( $"{num:С}");
            //Console.WriteLine( $"{num:P}");
            //int nim = int.Parse(Console.ReadLine());
            //if (num > 0)
            //{
            //    Console.WriteLine("число полож:");
            //}
            //else if (num == 0)
            //{
            //    Console.WriteLine("число 0");
            //}
            //else {
            //    Console.WriteLine( "число отцриц:");
            //}
            //int x = int.Parse(Console.ReadLine());
            //int y = int.Parse(Console.ReadLine());
            //int z = (x > y) ? (x + y) : (x - y);// если 1 тру, то 2, иначе 3 
            string ngame = Console.ReadLine().ToLower();
            switch (ngame) {
                case "minecraft": Console.WriteLine("ваша игра minecraft");
                    break;// 1 case
                case "Dota2": Console.WriteLine( "ваша игра дота2");
                    break;
                default:
                    Console.WriteLine( "игра не найдена");
                    break;
            }

            






        }
    }
}

