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

        public override bool Equals(object obj)
        {
            if (obj == null || obj.GetType() != GetType()) return false;
            Person p = (Person)obj;
            return name == p.name && surname == p.surname && birthDate == p.birthDate;
        }

        public static bool operator ==(Person a, Person b) => Equals(a, b);
        public static bool operator !=(Person a, Person b) => !Equals(a, b);
        public override int GetHashCode() => (name, surname, birthDate).GetHashCode();

        public virtual object DeepCopy() => new Person(name, surname, birthDate);
    }
}
