using System;
using System.Text;

namespace MagazineProject.Part1
{
    class Magazine
    {
        private string title;
        private Frequency frequency;
        private DateTime releaseDate;
        private int circulation;
        private Article[] articles = new Article[0];

        public Magazine(string title, Frequency frequency, DateTime releaseDate, int circulation)
        {
            this.title = title;
            this.frequency = frequency;
            this.releaseDate = releaseDate;
            this.circulation = circulation;
        }

        public Magazine() : this("Новый журнал", Frequency.Monthly, new DateTime(2026, 1, 1), 1000) { }

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public Frequency Frequency
        {
            get { return frequency; }
            set { frequency = value; }
        }

        public DateTime ReleaseDate
        {
            get { return releaseDate; }
            set { releaseDate = value; }
        }

        public int Circulation
        {
            get { return circulation; }
            set { circulation = value; }
        }

        public Article[] Articles
        {
            get { return articles; }
            set { articles = value ?? new Article[0]; }
        }

        public double AverageRating
        {
            get
            {
                if (articles.Length == 0) return 0.0;

                double sum = 0;
                foreach (Article article in articles)
                    sum += article.Rating;
                return sum / articles.Length;
            }
        }

        public bool this[Frequency value]
        {
            get { return frequency == value; }
        }

        public void AddArticles(params Article[] newArticles)
        {
            if (newArticles == null) return;

            int oldLength = articles.Length;
            Array.Resize(ref articles, oldLength + newArticles.Length);
            Array.Copy(newArticles, 0, articles, oldLength, newArticles.Length);
        }

        private string GetInfo()
        {
            return $"Журнал «{title}», периодичность: {frequency}, " +
                   $"дата выхода: {releaseDate:dd.MM.yyyy}, тираж: {circulation}";
        }

        public override string ToString()
        {
            StringBuilder result = new StringBuilder(GetInfo());
            result.AppendLine().Append("Статьи:");

            if (articles.Length == 0) result.Append(" нет");
            foreach (Article article in articles)
                result.AppendLine().Append("  - ").Append(article);

            return result.ToString();
        }

        public virtual string ToShortString()
        {
            return $"{GetInfo()}, средний рейтинг статей: {AverageRating:F2}";
        }
    }
}
