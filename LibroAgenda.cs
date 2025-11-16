using MiProyectoAgenda;
using System;
using System.Collections.Generic;

namespace MiProyectoAgenda
{
    internal class AddressBook
    {
        private List<Contact> contacts = new List<Contact>();

        public void AddContact(Contact contact)
        {
            contacts.Add(contact);
            Console.WriteLine("Contacte agendado de manera correcta");
        }

        public void ShowContacts()
        {
            Console.WriteLine("Lista de contactos");

            if (contacts.Count == 0)
            {
                Console.WriteLine("no contactos encontrados");
                return;
            }

            foreach (var c in contacts)
            {
                c.Display();
            }
        }

        public void SearchContact(int id)
        {
            var contact = contacts.Find(c => c.Id == id);

            if (contact == null)
            {
                Console.WriteLine("No contacto encontrados");
            }
            else
            {
                contact.Display();
            }
        }
    }
}
