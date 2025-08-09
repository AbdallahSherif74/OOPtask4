using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPtask4
{
    internal class DerivedClass2:BaseClass
    {
        public new void DisplayMessage()
        {
            Console.WriteLine("Message from DerivedClass2");

        }
        //using Keyword New To Hide Inherited Member [method/property/field] That Cause a Compile-time [Static] Polymorphism
        //Using Keyword Override To Override Inherited Member That Is Must be Marked As Virtual and Public in its First Appearance That Cause a Run-time [Dynamic] Polymorphism 

    }
}
