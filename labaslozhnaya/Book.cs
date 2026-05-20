using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labaslozhnaya
{
    internal class Book : Media
    {
        public int Pages { get; set; }
        public string Genre { get; set; }

        public Book(string title, string author, int yearPublished, int pages, string genre) : base(title, author, yearPublished)
        {
            this.Pages = pages;
            this.Genre = genre;
        }
        public override string ToString()
        {
            return base.ToString() +
                   $", Страниц: {Pages}, Жанр: {Genre}";
        }
    }
}
