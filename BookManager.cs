namespace BookManagement
{
    public class BookManager
    {
        private List<Book> books = new List<Book>();

        public void AddBook(Book book)
        {
            if (book == null)
            {
                throw new ArgumentNullException("Book cannot be null");
            }
            books.Add(book);
        }

        public List<Book> GetAllBooks()
        {
            List<Book> result = new List<Book>();
            for (int i = 0; i < books.Count; i++)
            {
                result.Add(books[i]);
            }
            return result;
        }

        public List<Book> SearchByTitle(string title)
        {
            List<Book> found = new List<Book>();
            
            if (title == null || title.Trim() == "")
            {
                return found;
            }

            string searchTitle = title.Trim().ToLower();
            
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].Title.ToLower().Contains(searchTitle))
                {
                    found.Add(books[i]);
                }
            }
            
            return found;
        }

        public List<Book> SearchByAuthor(string author)
        {
            List<Book> found = new List<Book>();
            
            if (author == null || author.Trim() == "")
            {
                return found;
            }

            string searchAuthor = author.Trim().ToLower();
            
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].Author.ToLower().Contains(searchAuthor))
                {
                    found.Add(books[i]);
                }
            }
            
            return found;
        }

        public List<Book> SearchByYear(int year)
        {
            List<Book> found = new List<Book>();
            
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].Year == year)
                {
                    found.Add(books[i]);
                }
            }
            
            return found;
        }

        public List<Book> Search(string searchTerm)
        {
            List<Book> found = new List<Book>();
            
            if (searchTerm == null || searchTerm.Trim() == "")
            {
                return found;
            }

            string term = searchTerm.Trim().ToLower();
            
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].Title.ToLower().Contains(term) || 
                    books[i].Author.ToLower().Contains(term))
                {
                    found.Add(books[i]);
                }
            }
            
            return found;
        }

        public int Count
        {
            get { return books.Count; }
        }
    }
}
