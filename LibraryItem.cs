namespace BookManagement
{
    public abstract class LibraryItem
    {
        private string title = "";

        public string Title
        {
            get
            {
                return title;
            }
            set
            {
                if (value == null || value.Trim() == "")
                {
                    throw new ArgumentException("Title cannot be empty");
                }
                title = value.Trim();
            }
        }

        protected LibraryItem(string title)
        {
            this.Title = title;
        }

        public abstract string GetDescription();
    }
}
