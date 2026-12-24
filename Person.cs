using System;

namespace MagazineProject
{
    class Person
    {
        private string name;
        private string surname;
        private DateTime birthDate;

        public Person(string name, string surname, DateTime birthDate)
        {
            this.name = name;
            this.surname = surname;
            this.birthDate = birthDate;
        }

        public Person() : this("Иван", "Иванов", new DateTime(2000, 1, 1)) { }

        public string Name { get { return name; } set { name = value; } }
        public string Surname { get { return surname; } set { surname = value; } }
        public DateTime BirthDate { get { return birthDate; } set { birthDate = value; } }
        public int BirthYear
        {
            get { return birthDate.Year; }
            set { birthDate = birthDate.AddYears(value - birthDate.Year); }
        }

        public override string ToString() => $"{name} {surname}, {birthDate:dd.MM.yyyy}";
        public virtual string ToShortString() => $"{name} {surname}";
    }
}
