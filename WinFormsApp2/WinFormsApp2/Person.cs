using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp2
{
    public class Person
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Phone { get; set; }

        public Person(string id, string name, int age, string phone)
        {
            ID = id;
            Name = name;
            Age = age;
            Phone = phone;
        }
        public virtual string GetInfo()
        {
            return $"ID: {ID} | Name: {Name} | Age: {Age} | Phone: {Phone}";
        }
    }
}
