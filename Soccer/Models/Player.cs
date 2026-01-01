using System.ComponentModel.DataAnnotations;

namespace Soccer.Models
{   
    public class Player
    {
        [Display(Name = "Айді")]
        public int Id { get; set; }

        [Display(Name = "Ім'я футболіста")]
        public string? Name { get; set; }

        [Display(Name = "Вік")]
        public int Age { get; set; }

        [Display(Name = "Позиція на полі")]
        public string? Position { get; set; }

        [Display(Name = "Айді команди")]
        public int TeamId { get; set; }

        [Display(Name = "Назва команди")]
        public Team? Team { get; set; }
    }
}