namespace BookManagement
{
    public class Book : LibraryItem
    {
        private string author = "";
        private int year;

        public string Author
        {
            get
            {
                return author;
            }
            set
            {
                if (value == null || value.Trim() == "")
                {
                    throw new ArgumentException("Author cannot be empty");
                }
                author = value.Trim();
            }
        }

        public int Year
        {
            get
            {
                return year;
            }
            set
            {
                if (value < 0 || value > DateTime.Now.Year)
                {
                    throw new ArgumentException("Year must be between 0 and " + DateTime.Now.Year);
                }
                year = value;
            }
        }

        public Book(string title, string author, int year) : base(title)
        {
            this.Author = author;
            this.Year = year;
        }

        public override string ToString()
        {
            return "\"" + Title + "\" by " + Author + " (" + Year + ")";
        }

        public override string GetDescription()
        {
            return "Book: \"" + Title + "\" by " + Author + " (" + Year + ")";
        }
    }
}
