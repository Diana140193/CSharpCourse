 using System;
using System.Collections.Concurrent;
using System.Reflection.Metadata;
using System.Text;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {        
        }
        static void StringFormat()
        {
            string name = "John";
            int age = 30;
            string str1 = string.Format("My name is {0} and i'm {1}", name, age);
            //string str2 = "My name is " + name + " and i'm " + age;

            //string str2 = $"My name is {name} and i'm {age}";

            string str3 = "My name is \nJohn";
            string str4 = "I'm \t30";
            string str5 = $"My name is {Environment.NewLine}John";
            string str6 = "I'm John and i'm a \"good\" programmer. Dable tab C:\\diana\\text.txt";
            string str7 = @"Dable tab C:\diana\text.txt";

            Console.WriteLine(str3);
            Console.WriteLine(str4);
            Console.WriteLine(str5);
            Console.WriteLine(str6);
        
            Console.WriteLine(str7);

        }
        static void StringBuilderDemo()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("My ");
            sb.Append("name ");
            sb.Append("is ");
            sb.Append("John");
            sb.AppendLine("!");
            sb.AppendLine("Hello");

            string str = sb.ToString();
            Console.WriteLine(str);
        }
        
        static void StringModification()
        {
            string nameConcat = string.Concat("My ", "name ", "is ", "John");
            Console.WriteLine(nameConcat);

            nameConcat = string.Join(" ", "My", "name", "is", "John");
            Console.WriteLine(nameConcat);

            nameConcat = nameConcat.Insert(0, "By the way, ");
            Console.WriteLine(nameConcat);

            nameConcat = nameConcat.Remove(0, 1);
            Console.WriteLine(nameConcat);

            string replaced = nameConcat.Replace('n', 'z');
            Console.WriteLine(replaced);

            string data = "12;28;34;25;64";
            string[] spliData = data.Split(';');
            string first = spliData[0];
            Console.WriteLine(first);

            char[] chars = nameConcat.ToCharArray();
            Console.WriteLine(chars[0]);
            Console.WriteLine(nameConcat[0]);

            string lower = nameConcat.ToLower();
            Console.WriteLine(lower);

            string upper = nameConcat.ToUpper();
            Console.WriteLine(upper);

            string john = " My name is John";
            Console.WriteLine(john.Trim());
        }
        static void StringEmtiness()
        {
            string str =string.Empty; // same as ""


            string empty = "";
            string whiteSpaced = " ";
            string notEmpty = " b";
            string nullString = null;

            Console.WriteLine("IsNullOrEmpty");
            bool isNullOrEmpty = string.IsNullOrEmpty(nullString);
            Console.WriteLine(isNullOrEmpty);

            isNullOrEmpty = string.IsNullOrEmpty(whiteSpaced);
            Console.WriteLine(isNullOrEmpty);

            isNullOrEmpty = string.IsNullOrEmpty(notEmpty);
            Console.WriteLine(isNullOrEmpty);

            isNullOrEmpty = string.IsNullOrEmpty(empty);
            Console.WriteLine(isNullOrEmpty);

            Console.WriteLine();
            Console.WriteLine("IsNullOrWhiteSpace");

            bool isNullOrWhiteSpace = string.IsNullOrWhiteSpace(nullString);
            Console.WriteLine(isNullOrWhiteSpace);

            isNullOrWhiteSpace = string.IsNullOrWhiteSpace(whiteSpaced);
            Console.WriteLine(isNullOrWhiteSpace);

            isNullOrWhiteSpace = string.IsNullOrWhiteSpace(notEmpty);
            Console.WriteLine(isNullOrWhiteSpace);

            isNullOrWhiteSpace = string.IsNullOrWhiteSpace(empty);
            Console.WriteLine(isNullOrWhiteSpace);
 
        }
        static void Queryingstrings()
        {
            string name = "abracadabra";
            bool containsA = name.Contains('a');
            bool containsE = name.Contains('E');

            Console.WriteLine(containsA);
            Console.WriteLine(containsE);

            bool endsWithAbra = name.EndsWith("abra");
            Console.WriteLine(endsWithAbra);

            bool startWithAbra = name.StartsWith("abra");
            Console.WriteLine(startWithAbra);

            int indexofa = name.IndexOf('a', 1);
            Console.WriteLine(indexofa);

            int lastindexofR = name.LastIndexOf('r');
            Console.WriteLine(lastindexofR);

            Console.WriteLine(name.Length);
        }
        static void ComparisonOperetors()
        {
            string name = "abracadabra";
            bool containsA = name.Contains('a');
            bool containsE = name.Contains('e');

            Console.WriteLine(containsA);
            Console.WriteLine(containsE);

            string abc = string.Concat("a", "b", "c");
            Console.WriteLine(abc);

            Console.WriteLine(int.MinValue);

            int x = 1;
            string xStr = x.ToString();
            Console.WriteLine(xStr);
            Console.WriteLine(x);
        }
        static void Mathoperations()
        {
            int x = 1;
            int y = 2;

            int z = x + y;
            int k = x - y;
            int a = z + k - y;

            Console.WriteLine(z); 
            Console.WriteLine(k); 
            Console.WriteLine(a); 
        }
        static void IncremaentDecrementDemo()
        {
            int x = 1;
            x = x + 1;
            Console.WriteLine(x);

            x++;
            Console.WriteLine(x);

            ++x;
            Console.WriteLine(x);

            x = x - 1;
            x--;
            --x;
            Console.WriteLine(x);

            Console.WriteLine("Learn about increments");
            Console.WriteLine($"Last x state is {x}");

            int j = x++;
            Console.WriteLine(j);
            Console.WriteLine(x);

            j = x++;
            Console.WriteLine(j);
            Console.WriteLine(x);

            x += 2;
            Console.WriteLine(x);  
        }        static void Overflow()
        {
            uint x = uint.MaxValue;

            System.Console.WriteLine(x);

            x = x +1;

            System.Console.WriteLine(x);

            x = x - 1;
            System.Console.WriteLine(x);
        }
        static void VariablesScope()
        {
            var a = 1;
            {
                var b = 2;
                {
                    var c = 3;
                    System.Console.WriteLine(a);
                    System.Console.WriteLine(b);
                    System.Console.WriteLine(c);
                }
            }
        }
        static void Literals()
        {
            int x = 0b11;
            int y = 0b1001;
            int k = 0b10001001;
            int m = 0b1000_1001;

            System.Console.WriteLine(x);
            System.Console.WriteLine(y);
            System.Console.WriteLine(k);
            System.Console.WriteLine(m);

            x = 0x1f;
            y = 0xFF0d;
            k = 0x1FAB30EF;
            m = 0x1FAB_30EF;
            
            System.Console.WriteLine();
             
            System.Console.WriteLine(x);
            System.Console.WriteLine(y);
            System.Console.WriteLine(k);
            System.Console.WriteLine(m);

            System.Console.WriteLine();

            System.Console.WriteLine(4.5e2);
            System.Console.WriteLine(3.1E-1);

            System.Console.WriteLine();

            System.Console.WriteLine('\x78');
            System.Console.WriteLine('\x5A');

            System.Console.WriteLine('\u0420');
            System.Console.WriteLine('\u0421');
        }
        
        static void Variables()
        {
            int  x = -1;

            int y;
            y = 2;

            //Int32 x1 = -1;
            
            //uint z = -1;

            float f = 1.1f;

            double d = 2.3;

            int x2 = 0;
            int x3 = new int();  

            var a = 1;
            var b = 1.2;

            //Dictionary<int, string> dict = new Dictionary<int, string>();

            //var dict = new Dictionary<int, string>();

            decimal money = 3.0m;

            char character = 'A';
            string name = "Jonh";

            bool canDrive = true;
            bool canDraw = false;

            object obj1 = 1;
            //object obj2 = obj2;

            System.Console.WriteLine(a);
            System.Console.WriteLine(name);

        }
    }
}