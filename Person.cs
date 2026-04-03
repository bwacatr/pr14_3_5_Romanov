using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    class Person
    {
        private string name;
        private string surname;
        private string patronymic;
        private int age;
        private int weight;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string Surname
        {
            get { return surname; }
            set { surname = value; }
        }
        public string Patronymic
        {
            get { return patronymic; }
            set { patronymic = value; }
        }
        public int Age
        {
            get { return age; }
            set { age = value; }
        }
        public int Weight
        {
            get { return weight; }
            set { weight = value; }
        }

        public Person(string name, string surname, string patronymic, int age, int weight)
        {
            this.name = name;
            this.surname = surname;
            this.patronymic = patronymic;
            this.age = age;
            this.weight = weight;
        }

        public Person(string name, string surname, string patronymic)
        {
            this.name = name;
            this.surname = surname;
            this.patronymic = patronymic;
            
        }

        public string ToString()
        {
            return $"{surname} {name} {patronymic}. Возраст: {age}. Вес: {weight}";
        }
    }
}
