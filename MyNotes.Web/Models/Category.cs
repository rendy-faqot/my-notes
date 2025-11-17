using System.ComponentModel.DataAnnotations;

namespace MyNotes.Web.Models;

public class Category
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; }

    public ICollection<Note> Notes { get; set; }
}
