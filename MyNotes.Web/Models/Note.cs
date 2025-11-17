using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MyNotes.Web.Models;

public class Note
{
    public int Id { get; set; }
    
    [Required, StringLength(200)]
    public string Title { get; set; } = String.Empty;
    
    [StringLength(1000)]
    public string Description { get; set; } = String.Empty;
    
    // Category relationship
    public int? CategoryId { get; set; }
    [ValidateNever]
    public Category Category { get; set; }

    // Soft delete
    public bool IsDeleted { get; set; } = false;
}
