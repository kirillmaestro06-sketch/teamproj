using System;

namespace MagazineProject
{
    class Article
    {
        public Person Author { get; set; }
        public string Title { get; set; }
        public double Rating { get; set; }

        public Article(Person author, string title, double rating)
        {
            Author = author;
            Title = title;
            Rating = rating;
        }

        public Article() : this(new Person(), "Без названия", 0.0) { }

        public override string ToString()
        {
            return $"«{Title}», автор: {Author}, рейтинг: {Rating:F2}";
        }
    }
}
