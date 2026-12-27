using System;

namespace MagazineProject
{
    class Edition
    {
        protected string title;
        protected DateTime releaseDate;
        protected int circulation;

        public Edition(string title, DateTime releaseDate, int circulation)
        {
            Title = title;
            ReleaseDate = releaseDate;
            Circulation = circulation;
        }

        public Edition() : this("Без названия", new DateTime(2000, 1, 1), 0) { }

        public string Title { get { return title; } set { title = value; } }
        public DateTime ReleaseDate { get { return releaseDate; } set { releaseDate = value; } }
        public int Circulation
        {
            get { return circulation; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Тираж не может быть отрицательным: допустимы значения от 0.");
                circulation = value;
            }
        }

        public virtual object DeepCopy() => new Edition(title, releaseDate, circulation);

        public override bool Equals(object obj)
        {
            if (obj == null || obj.GetType() != GetType()) return false;
            Edition e = (Edition)obj;
            return title == e.title && releaseDate == e.releaseDate && circulation == e.circulation;
        }

        public static bool operator ==(Edition a, Edition b) => Equals(a, b);
        public static bool operator !=(Edition a, Edition b) => !Equals(a, b);
        public override int GetHashCode() => (title, releaseDate, circulation).GetHashCode();

        public override string ToString() =>
            $"{title}, дата выхода: {releaseDate:dd.MM.yyyy}, тираж: {circulation}";
    }
}
