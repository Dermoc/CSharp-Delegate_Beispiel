using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegatenBeispiel
{
    public delegate bool FilterDelegate(string str);




    internal class Program
    {
        static void Main(string[] args)
        {

            List<string> namen = new List<string>()
            {
                "Horsti",
                "Aline",
                "Hevin",
                "Peters",
                "Klaui",
                "Fritz"
            };



            List<string> newList = ReturnNewList(namen, (name) => { return name[0] == 'A'; });

            foreach (string name in newList)
            {
                Console.WriteLine(name);
            }


        }

        static List<string> ReturnNewList(List<string> original, FilterDelegate filterMethod)
        {
            List<string> newList = new List<string>();

            foreach (string str in original)

            {
                if (filterMethod(str) == true)
                    newList.Add(str);
            }
            return newList;
        }

        


    }

}
