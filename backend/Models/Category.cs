using System;
using System.Collections.Generic;

namespace Quick_Dish.Models;

public partial class Category : IEntityWithId
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "longtext")]
    public string? ImagePath { get; set; }

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    [System.Text.Json.Serialization.JsonPropertyName("image_base64")]
    public string? ImageBase64 { get; set; }

    public int DisplayOrder { get; set; }

    public bool? Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
