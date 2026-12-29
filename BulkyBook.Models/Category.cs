using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace BulkyBook.Models
{
    public class Category
    {
        //[Key]
        public int Id { get; set; }

        [Display(Name = "Category Name")]
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Display Order")]
        //[ValidateNever]
        [Range(0,100, ErrorMessage = "Range must be between 0 and 100!!")]
        public int DisplayOrder { get; set; }
    }
}
