using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labaslozhnaya
{
    internal class MusicAlbum : Media
    {
        public string Artist { get; set; }
        public int NumberOfTracks { get; set; }

        public MusicAlbum(string title, string author, int yearPublished, string artist, int numberOfTracks) : base(title, author, yearPublished)
        {
            Artist = artist;
            NumberOfTracks = numberOfTracks;
        }
        public override string ToString()
        {
            return base.ToString() +
                   $", Исполнитель: {Artist}, Треков: {NumberOfTracks}";
        }
    }
}
