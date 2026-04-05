using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_CheckUncheck
{
    internal class Program
    {
        static void Main(string[] args)
        {
			try
			{
                Check_Uncheck();

            }
			catch (Exception ex)
			{

				Console.WriteLine(ex.Message);
			}
			finally
			{
			Console.ReadLine();
            }
        }

        private static void Check_Uncheck()
        {
            
            Console.WriteLine("=================");
            Console.WriteLine();

            Console.WriteLine("Uncheck");
            Console.WriteLine("-----------------");

            unchecked
            {
                int max = int.MaxValue;
                int max1 = max++;
                Console.WriteLine(max1);
            }
            Console.WriteLine();

            Console.WriteLine("Check");
            Console.WriteLine("-----------------");

            checked
            {
                int max = int.MaxValue;
                int max1 = max++;
                Console.WriteLine(max1);
            }
            Console.WriteLine();
            Console.WriteLine();
        }
    }
}
