using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class Director
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; }

    [JsonIgnore]  // Prevent Movies from being required in API input JSON
    public ICollection<Movie> Movies { get; set; }
}
