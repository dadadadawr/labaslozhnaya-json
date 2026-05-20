using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace labaslozhnaya
{
    internal class Library<T> : IMediaManager<T> where T : Media
    {
        private readonly List<T> mediaCollection = new();
        private readonly Dictionary<string, T> mediaDictionary = new();

        public Library()
        {
            mediaCollection = new List<T>();
        }

        public void Add(T item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(mediaCollection));

            }
            if (mediaDictionary.ContainsKey(item.Title))
            {
                throw new InvalidOperationException($"Элемент '{item.Title}' уже существует в библиотеке.");
            }
            mediaCollection.Add(item);

            mediaDictionary.Add(item.Title, item);

        }

        public bool Remove(string title)
        {
            if (!mediaDictionary.ContainsKey(title))
            {
                throw new KeyNotFoundException($"Элемент с названием '{title}' не найден в библиотеке.");

            }
            T item = mediaDictionary[title];

            mediaCollection.Remove(item);
            mediaDictionary.Remove(title);
            return true;

        }

        public T FindByTitle(string title)
        {
            if (!mediaDictionary.ContainsKey(title))
            {
                throw new KeyNotFoundException($"Элемент с названием '{title}' не найден в библиотеке.");
            }
            return mediaDictionary[title];
        }

        public IEnumerable<T> FilterByYear(int year)
        {
            return mediaCollection.Where(m => m.YearPublished == year);
        }

        public IEnumerable<T> GetAllAvailable()
        {
            return mediaCollection.Where(m => m.IsAvailable);
        }

        public IEnumerable<T> GetUnavaible()
        {
            return mediaCollection.Where(m => !m.IsAvailable);
        }

        public IEnumerable<T> GetItemsAfterYear()
        {
            return mediaCollection.Where(m => m.YearPublished > DateTime.Now.Year);
        }

        public void BorrowMedia(string title)
        {
            T item = FindByTitle(title);

            if (!item.IsAvailable)
            {
                throw new InvalidOperationException($"Элемент '{title}' недоступен для заимствования.");
            }
            item.IsAvailable = false;
        }

        public void ReturnMedia(string title)
        {
            T item = FindByTitle(title);
            if (item.IsAvailable)
            {
                throw new InvalidOperationException($"Элемент '{title}' уже доступен в библиотеке.");
            }
            item.IsAvailable = true;
        }

        public void PrintAll()
        {
            foreach (var item in mediaCollection)
            {
                Console.WriteLine(item);
            }
        }

        public void ExportToJson(string path)
        {
            string json = JsonSerializer.Serialize(
                mediaCollection,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(path, json);
        }
    }
    }
