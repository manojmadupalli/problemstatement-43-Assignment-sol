using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class Movie
{
    [Required]
    public int Id { get; set; }
    
    [Required]
    public string Title { get; set; }
    
    [Required]
    public int ReleaseYear { get; set; }
    
    [Required]
    public int DirectorId { get; set; }
    
    [JsonIgnore]
    public Director Director { get; set; }
}
