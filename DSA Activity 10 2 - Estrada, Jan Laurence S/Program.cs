using System.Collections.Generic;
namespace dsa101
{
    class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                string[] names1 = new string[] {"mahesh", "sabnis", "manish", "sharma", "saket", "karnik"};
                string[] Names2 = new string[] {"suprotim", "agarwal", "vikram", "pendse", "mahesh", "mitkari" };

                HashSet<string> hSetN1 = new HashSet<string>(names1);
                Console.WriteLine("Data in First HashSet");
                foreach (var n in hSetN1)
                {Console.WriteLine(n); }
                Console.WriteLine("========================");
                Console.ReadKey();

                HashSet<string> hSetN2 = new HashSet<string>(Names2);
                Console.WriteLine("Data in Second HashSet");
                foreach (var a in hSetN2)
                { Console.WriteLine(a);}
                Console.WriteLine("========================");
                Console.ReadKey();

                HashSet<string> hSetN4 = new HashSet<string>(names1);
                HashSet<string> hSetN5 = new HashSet<string>(Names2);

                hSetN4.UnionWith(hSetN5);
                Console.Write("UNION{");
                foreach (var i in hSetN4)
                {
                    Console.Write($"{i} ");
                }
                Console.Write("}");

                Console.WriteLine("");
                Console.WriteLine("========================");
                Console.ReadKey();


                HashSet<string> hSetN6 = new HashSet<string>(names1);
                HashSet<string> hSetN7 = new HashSet<string>(Names2);

                hSetN6.IntersectWith(hSetN7);
                Console.Write("INTERSECTION{");
                foreach (var i in hSetN6)
                {
                    Console.Write($"{i} ");
                }
                Console.Write("}");

                Console.WriteLine("");
                Console.WriteLine("========================");
                Console.ReadKey();

                HashSet<string> hSetN8 = new HashSet<string>(names1);
                HashSet<string> hSetN9 = new HashSet<string>(Names2);

                hSetN8.ExceptWith(hSetN9);
                Console.Write("DIFFERENCE{");
                foreach (var i in hSetN8)
                {
                    Console.Write($"{i} ");
                }
                Console.Write("}");
                Console.WriteLine("");
                Console.WriteLine("========================");
                Console.ReadKey();

                HashSet<string> hSetN10 = new HashSet<string>(names1);
                HashSet<string> hSetN11 = new HashSet<string>(Names2);

                hSetN10.SymmetricExceptWith(hSetN11);
                Console.Write("SYMMETRIC DIFFERENCE{");
                foreach (var i in hSetN10)
                {
                    Console.Write($"{i} ");
                }
                Console.Write("}");

                Console.WriteLine("");
                Console.WriteLine("========================");
                Console.ReadKey();

                Console.WriteLine("The number of elements in the union operation is: " + hSetN4.Count);
                Console.WriteLine("The number of elements in the intersection operation is: " + hSetN6.Count);
                Console.WriteLine("The number of elements in the difference operation is: " + hSetN8.Count);
                Console.WriteLine("The number of elements in the synthetic difference operation is: " + hSetN10.Count);
            }



            catch (Exception e)
            {
                Console.WriteLine("Error Encountered " + e.ToString());
            }
            finally
            {
                Console.ReadKey();
            }
        }
    }
}