using System;

namespace MiProyectoAgenda
{
    internal class Contact
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }

        public Contact(int id, string name, string telephone, string email)
        {
            Id = id;
            Name = name;
            Telephone = telephone;
            Email = email;
        }

        public void Display()
        {
            Console.WriteLine($"{Id} - {Name} - {Telephone} - {Email}");
        }
    }
}