using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pr07___Menu
{
    public class Menu
    {
        public string Title;

        public MenuItem[] MenuItems;

        public int ItemCount = 0;

        public Menu() 
        {
        }
        public Menu(string title, int maxItems)
        { 
            Title = title;
            MenuItems = new MenuItem[maxItems];
        }

        public void AddMenuItem(MenuItem item)
        {
            if (ItemCount < MenuItems.Length)
            {
                MenuItems[ItemCount] = item;
                ItemCount++;
            }
            else
            {
                Console.WriteLine("Menuen er fuld");
            }
        }

        public void Show()
        {
            Console.WriteLine($"---{Title}---");
            for (int i = 0; i < ItemCount; i++)
            {
                MenuItems[i].ShowItem();
            }
        }



     
    }
}
