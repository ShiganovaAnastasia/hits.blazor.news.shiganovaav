using System.ComponentModel.DataAnnotations;

namespace NewsServerApp.Data
{
    public class Source
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Url { get; set; }

        public string? Description { get; set; }
    }
}
