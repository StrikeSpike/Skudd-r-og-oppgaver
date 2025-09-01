using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Skuddår_og_oppgaver
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //input fra bruker
            Console.WriteLine("tast inn et tall");
            string input = Console.ReadLine(); //Leser inn fra konsoll
            
            int tallet=int.Parse(input);//gjør til int
            
            //IsLeapYearBool (tallet); //kaller på metode

            bool isLeap=IsLeapYearBool (tallet);
            if (isLeap)
                Console.WriteLine("skuddår");
            else
            {
                Console.WriteLine("ikke skuddår");
            }

            //ny metode, har ikke no med skuddår
            Adder(4, 6);

            //myndig
            bool myndig =ErMyndig(18);
            if (myndig)
                Console.WriteLine("myndig");
            else
            {
                Console.WriteLine("ikke myndig");
            }

            Console.ReadLine();

        }

        //oppg1
        private static bool IsLeapYearBool (int tall)
        {
           
            if (tall % 4 == 0) //0 i rest så
                return true;//går ut ved return. avlutter metoden
            else
                return false;

        } 
        
        //oppg2
        private static void Adder (int tall1,int tall2)
        {
            Console.WriteLine(tall1 + tall2); 
        }

        static bool ErMyndig(int alder)
        {
            if (alder >= 18)
            {
                return true;  // personen er myndig
            }
            else
            {
                return false; // personen er ikke myndig
            }
        }

    }
}
