using Microsoft.AspNetCore.Mvc.Rendering;

namespace Soccer.Models
{
    public class IndexViewModel
    {
        public List<Player> Players { get; set; } = new();

        // фільтри
        public string? Position { get; set; }
        public int? TeamId { get; set; } // вибрана команда для фільтру
        public SelectList? TeamList { get; set; } // для випадаючого списку команд

        // пагінація
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public bool HasPrevious { get; set; }
        public bool HasNext { get; set; }

        // збереження сортувального порядку в посиланнях пагінації
        public string? CurrentSort { get; set; }
    }
}