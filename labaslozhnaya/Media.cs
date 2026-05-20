using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labaslozhnaya
{
    internal class Media
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int YearPublished { get; set; }

        public bool IsAvailable { get; set; }

        public Media(string title, string author, int yearPublished)
        {
            Title = title;
            Author = author;
            YearPublished = yearPublished;
        }
        public override string ToString()
        {
            return $"Название: {Title}, Автор: {Author}, Год: {YearPublished}, " +
                   $"Доступно: {(IsAvailable ? "Да" : "Нет")}";
        }
    }
}
