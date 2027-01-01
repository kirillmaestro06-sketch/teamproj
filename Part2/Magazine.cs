using System;
using System.Collections;
using System.Text;

namespace MagazineProject.Part2
{
    class Magazine : Edition, IRateAndCopy
    {
        private Frequency frequency;
        private ArrayList editors = new ArrayList();
        private ArrayList articles = new ArrayList();

        public Magazine(string title, Frequency frequency, DateTime releaseDate, int circulation)
            : base(title, releaseDate, circulation)
        {
            this.frequency = frequency;
        }

        public Magazine() : this("Новый журнал", Frequency.Monthly, new DateTime(2026, 1, 1), 1000) { }

        public Frequency Frequency
        {
            get { return frequency; }
            set { frequency = value; }
        }

        public ArrayList Articles
        {
            get { return articles; }
            set { articles = value ?? new ArrayList(); }
        }

        public ArrayList Editors
        {
            get { return editors; }
            set { editors = value ?? new ArrayList(); }
        }

        public double AverageRating
        {
            get
            {
                if (articles.Count == 0) return 0.0;

                double sum = 0;
                foreach (Article article in articles)
                    sum += article.Rating;
                return sum / articles.Count;
            }
        }

        public bool this[Frequency value]
        {
            get { return frequency == value; }
        }

        public double Rating
        {
            get { return AverageRating; }
        }

        public Edition Edition
        {
            get { return new Edition(title, releaseDate, circulation); }
            set
            {
                Title = value.Title;
                ReleaseDate = value.ReleaseDate;
                Circulation = value.Circulation;
            }
        }

        public void AddArticles(params Article[] newArticles)
        {
            if (newArticles != null) articles.AddRange(newArticles);
        }

        public void AddEditors(params Person[] newEditors)
        {
            if (newEditors != null) editors.AddRange(newEditors);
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

            if (articles.Count == 0) result.Append(" нет");
            foreach (Article article in articles)
                result.AppendLine().Append("  - ").Append(article);

            result.AppendLine().Append("Редакторы:");
            if (editors.Count == 0) result.Append(" нет");
            foreach (Person editor in editors)
                result.AppendLine().Append("  - ").Append(editor);

            return result.ToString();
        }

        public virtual string ToShortString()
        {
            return $"{GetInfo()}, средний рейтинг статей: {AverageRating:F2}";
        }

        public override object DeepCopy()
        {
            var copy = new Magazine(title, frequency, releaseDate, circulation);
            foreach (Person p in editors) copy.editors.Add(p.DeepCopy());
            foreach (Article a in articles) copy.articles.Add(a.DeepCopy());
            return copy;
        }

        public IEnumerable ArticlesWithRatingAbove(double min)
        {
            foreach (Article a in articles)
                if (a.Rating > min) yield return a;
        }

        public IEnumerable ArticlesWithTitle(string part)
        {
            foreach (Article a in articles)
                if (a.Title.Contains(part)) yield return a;
        }
    }
}
