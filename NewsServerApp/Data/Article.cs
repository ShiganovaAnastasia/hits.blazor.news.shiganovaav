using System.ComponentModel.DataAnnotations;

namespace NewsServerApp.Data
{
    public class Article
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Summary { get; set; } = string.Empty;

        public string? Content { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime PublishedDate { get; set; } = DateTime.Now;

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public int SourceId { get; set; }
        public Source? Source { get; set; }

        public string? Author { get; set; }

        /// <summary>Оценочное время чтения в минутах</summary>
        public int ReadingTimeMinutes { get; set; }

        /// <summary>Популярность (для сортировки «по популярности»)</summary>
        public int Views { get; set; }

        public bool IsFeatured { get; set; }
    }
}
