using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labaslozhnaya
{
    internal class Movie : Media
    {
        public double Duration { get; set; }

        public string Director { get; set; }

        public Movie(string title, string author, int yearPublished, double duration, string director) : base(title, author, yearPublished)
        {
            this.Duration = duration;
            this.Director = director;
        }
        public override string ToString()
        {
            return base.ToString() +
                   $", Длительность: {Duration} мин, Режиссёр: {Director}";
        }

    }
}
