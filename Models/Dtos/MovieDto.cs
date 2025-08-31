using System.ComponentModel.DataAnnotations;

namespace MovieCatalogApi.Models.Dtos
{
    public class MovieDto
    {
        [Required]
        public string Title { get; set; }
        
        [Required]
        public int ReleaseYear { get; set; }
        
        [Required]
        public int DirectorId { get; set; }
    }
}
