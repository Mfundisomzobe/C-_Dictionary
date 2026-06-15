using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
           var WardCounts = new Dictionary<string , int>();
            // Add
            Console.WriteLine("wards and number of patients");
            Console.WriteLine("============================");
            WardCounts["ICU"] = 15;
            WardCounts.Add("General ward", 20);
            WardCounts.Add("Surgical ward", 12);
            WardCounts.Add("Labour ward", 10);
         

            //Iterating through a Dictionary 
            foreach (var item in WardCounts)
            {
                Console.WriteLine($"Ward: {item.Key} \t Patients: {item.Value}");
            }
            Console.WriteLine();

            // Safe get
            Console.WriteLine("Safe get");
            Console.WriteLine("============================");
            if (WardCounts.TryGetValue("ICU", out int count))
                Console.WriteLine($"ICU has {count} patients");

            Console.WriteLine();

            // Check for existance 
            Console.WriteLine("Check for existance ");
            Console.WriteLine("============================");
            bool exists = WardCounts.ContainsKey("ICU");

            Console.WriteLine($"Does ICU ward Exists?: {exists}");

            Console.WriteLine();
            


            Console.ReadLine();
        }
    }
}
