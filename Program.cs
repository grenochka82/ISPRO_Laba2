using System;
using System.Runtime.CompilerServices;
namespace Program {
    class Program {
        static void Main(string[] args) {
            //Console.WriteLine( "Hello World!");
            //double a= 10;
            //double b = 3;
            //double c = a / b;
            //Console.WriteLine($"Переменная c= {c}");
            //double x = 10.0 / 3; // если нет .0 будет целое число 
            //Console.WriteLine($"Переменная x= {x}");
            //int x1 = 4;
            //int y1 = ++x1;
            //Console.WriteLine( $"x1- {x1}, y1- {y1}");// возвращаем и устанавиливаем 
            //int x2 = 4;
            //int y2 = x2++;
            //Console.WriteLine($"x2= {x2}, y2= {y2}");// установили и вернули из-за ++
            //int x = 10/5*2;
            //Console.WriteLine( x++ + ++x);// x=1, другой х=3, будет 4 
            //Console.WriteLine( 10/5*2);
            //double a = 0.1; 
            //double b = 0.2;
            //double c = a + b;
            //double d = 0.3;
            //Console.WriteLine( c==d);// выводит тру, а не волс тк децимал "более точный"
            //decimal x = 0.1m; 
            //decimal y = 0.2m;
            //decimal z = a + b;
            //decimal e = 0.3m;
            //Console.WriteLine( c == d);
            //сравнивает на равество, выводит тру или фолс
            //int a = 25;
            //int b = 17;
            //Console.WriteLine( a ==b);
            //// сравнивает 2 операнда и-> тру кесли не равны, иначе фолс
            //int a1 = 45;
            //int b1 = 13;
            //Console.WriteLine( a !=b);
            //Console.WriteLine( a!=45);
            ////операция меньше чем. если первое <второго тру, иначе фолс 
            //int a1 = 45;
            //int b1 = 13;
            //Console.WriteLine(a < b);
            ////больче чем. тру -> если 1 б 2, иначе фолс
            //int a1 = 45;
            //int b1 = 13;
            //Console.WriteLine(a > b);
            ////тру -> 1 меньше 2,иначе фолс
            //int a1 = 45;
            //int b1 = 13;
            //Console.WriteLine(a <= b);
            //// тру ->1 б и = 2, иначе фолс 
            //int a1 = 45;
            //int b1 = 13;
            //Console.WriteLine(a >= b);
            ////  
            //bool x1 = (5 < 6) | (4 > 6);
            //bool x2 = (5 < 6) | (4 > 6);
            //Console.WriteLine(x1);
            //Console.WriteLine(x2);
            ////
            //bool x1 = (5 < 6) & (4 > 6);
            //bool x2 = (5 < 6) & (4 > 6);
            //Console.WriteLine(x1);
            //Console.WriteLine(x2);
            ////
            //bool x1 = (5 < 6) || (4 > 6);
            //bool x2 = (5 < 6) || (4 > 6);
            //Console.WriteLine(x1);
            //Console.WriteLine(x2);
            ////
            //bool x1 = (5 < 6) && (4 > 6);
            //bool x2 = (5 < 6) && (4 > 6);
            //Console.WriteLine(x1);
            //Console.WriteLine(x2);
            //отрицание 
            //bool a = true;
            //bool b = !a;
            //Console.WriteLine( b);
            //////
            //bool x1 = (5 > 6) ^ (4 < 6);
            //bool x2 = (50 > 6) ^ (4/2 <2);
            //Console.WriteLine(x1);
            //Console.WriteLine(x2);
            //int a = 10;
            //byte b = (byte)(a + 30);//(без byte ошибка  )
            //// ushort с 8 бит до 16 может расщиряться 
            //byte a = 4;
            //ushort b = a;
            //int a = 250;
            //int b = 10;
            //byte c = (byte)(a + b);
            //double number = 1234.56789;
            //Console.WriteLine( "{0:F2}", number );
            //Console.WriteLine( "{0:C}", number);
            //Console.WriteLine( "{0:P}", 0.1234);
            // логчиеское или | , & логическое и, && или || если первое условие фолс, то дальше не будет вычислять, иначе дальше идут вычисления 
            /////////////////////////////
            /////////////////////////////
            /////////////////////////////
            ///
            //int x;
            //double num = 313.213123123;
            ////Console.WriteLine( $"{num:F3}"); //f3 щк f2   количество знаков после запятой 
            //Console.Write("Введите целое число");
            //string? input = Console.Readline();
            //int number = Convert.ToInt32(input);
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
            //int x = 3;
            //int y = 2;

            //int z = x < y ? (x + y) : (x - y);
            //Console.WriteLine( z);
            //////////////////////////////
            // switch/case
            //string game = "Dota 2";
            //switch (game) 
            //{
            //    case "Dota 2":
            //        Console.WriteLine( "Ваша игра - Dota2");
            //        break;
            //    case "CS":
            //        Console.WriteLine( "Выша игра - Counter-Strike");
            //        break;
            //    case "Minecraft":
            //        Console.WriteLine( "Ваша игра - Minecraft");
            //        break;
            //    default:
            //        Console.WriteLine( "Игра не найдена");
            //        break;
            //}

            // если мы хотим, чтобы, наоборот, после выполнения текущего блока case выполнялся другой блок case, то мы можем использовать вместо break оператор goto case
            //string game = "Dota 2";
            //switch (game)
            //{
            //    case "Dota 2":
            //        Console.WriteLine("Ваша игра - Dota2");
            //        break;
            //    case "CS":
            //        Console.WriteLine("Выша игра - Counter-Strike");
            //        break;
            //    case "Minecraft":
            //        Console.WriteLine("Ваша игра - Minecraft");goto case "Dota 2";
            //        break;
            //    default:
            //        Console.WriteLine("Игра не найдена");
            //        break;
            //}






        }
    }
}

