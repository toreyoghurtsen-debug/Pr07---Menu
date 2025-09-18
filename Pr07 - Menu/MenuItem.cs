using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pr07___Menu
{
    public class MenuItem
    {
        public string Title;

        public MenuItem(string title)
        {
            Title = title;
        }
        public MenuItem()
        { 
        }
        public void ShowItem()
        {
            Console.WriteLine($"{Title}: ");
        }
    }
}
