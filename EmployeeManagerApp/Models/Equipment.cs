using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagerApp.Models;

public class Equipment
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Item name is required.")]
    [StringLength(100, ErrorMessage = "Item name cannot exceed 100 characters.")]
    [Display(Name = "Item Name")]
    public string ItemName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    [StringLength(50, ErrorMessage = "Category cannot exceed 50 characters.")]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "Price is required.")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(typeof(decimal), "1", "500000", ErrorMessage = "Price must be between 1 and 500,000.")]
    public decimal Price { get; set; }
}