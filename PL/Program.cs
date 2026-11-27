using System;
using System.Text;
using BLL;
using DAL;

namespace PL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            EntityContext context = new EntityContext("students.json");
            EntityService service = new EntityService(context);
            Menu menu = new Menu(service);
            menu.MainMenu();
        }
    }
}