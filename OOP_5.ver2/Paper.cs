namespace Lab5_Version2
{
    public class Paper
    {
        public string Title { get; set; }
        public int PagesCount { get; set; }
        public int ReferencesCount { get; set; }
        public double UniquenessLevel { get; set; }
        public double TranslationCost { get; set; }
        public int EditsCount { get; set; } // Кількість правок

        public Paper(string title, int pages, int references, double uniqueness)
        {
            Title = title;
            PagesCount = pages;
            ReferencesCount = references;
            UniquenessLevel = uniqueness;
        }

        // БІНАРНІ ОПЕРАТОРИ
        public static Paper operator +(Paper p, int pages)
        {
            p.PagesCount += pages;
            return p;
        }

        public static Paper operator -(Paper p, int pages)
        {
            p.PagesCount -= pages;
            if (p.PagesCount < 0) p.PagesCount = 0;
            return p;
        }

        public static bool operator >(Paper p1, Paper p2)
        {
            return p1.UniquenessLevel > p2.UniquenessLevel;
        }

        public static bool operator <(Paper p1, Paper p2)
        {
            return p1.UniquenessLevel < p2.UniquenessLevel;
        }

        // ПРАВИЛО C#: Якщо перевантажуєш == та !=, обов'язково треба перевизначити Equals та GetHashCode
        public static bool operator ==(Paper p1, Paper p2)
        {
            // Перевірка на null
            if (ReferenceEquals(p1, null) || ReferenceEquals(p2, null))
                return ReferenceEquals(p1, p2);

            return p1.ReferencesCount == p2.ReferencesCount;
        }

        public static bool operator !=(Paper p1, Paper p2)
        {
            return !(p1 == p2);
        }

        public override bool Equals(object obj)
        {
            if (obj is Paper otherPaper)
                return this == otherPaper;
            return false;
        }

        public override int GetHashCode()
        {
            return ReferencesCount.GetHashCode();
        }

        // УНАРНІ ОПЕРАТОРИ
        public static Paper operator ++(Paper p)
        {
            p.EditsCount++;
            return p;
        }

        public static Paper operator --(Paper p)
        {
            p.EditsCount--;
            if (p.EditsCount < 0) p.EditsCount = 0;
            return p;
        }
    }
}