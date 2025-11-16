using MiProyectoAgenda;
using System;

namespace MiProyectoAgenda
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AddressBook agenda = new AddressBook();
            bool running = true;

            while (running)
            {
                Console.WriteLine("Proyecto Agenda");
                Console.WriteLine("1. Agrega contacto");
                Console.WriteLine("2. Mostrar contactos");
                Console.WriteLine("3. Buscar contactos");
                Console.WriteLine("4. Salir");
                Console.Write("Elegir una opcion : ");

                string option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        Console.Write("Ingresar ID: ");
                        int id = int.Parse(Console.ReadLine());

                        Console.Write("Ingresar nombre  ");
                        string name = Console.ReadLine();

                        Console.Write("Ingresar Telefono: ");
                        string tel = Console.ReadLine();

                        Console.Write("Ingresar email ");
                        string email = Console.ReadLine();

                        Contact newContact = new Contact(id, name, tel, email);
                        agenda.AddContact(newContact);

                        break;

                    case "2":
                        agenda.ShowContacts();
                        break;

                    case "3":
                        Console.Write("Ingresar id para buscar ");
                        int searchId = int.Parse(Console.ReadLine());
                        agenda.SearchContact(searchId);
                        break;

                    case "4":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Opcion invalida");
                        break;
                }
            }
        }
    }
}