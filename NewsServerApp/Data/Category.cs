using System.ComponentModel.DataAnnotations;

namespace NewsServerApp.Data
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        /// <summary>CSS-класс цвета бейджа (Bootstrap)</summary>
        public string ColorClass { get; set; } = "bg-primary";

        /// <summary>Эмодзи-иконка категории</summary>
        public string Icon { get; set; } = "📰";
    }
}
