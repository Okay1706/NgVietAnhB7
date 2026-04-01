using System.ComponentModel.DataAnnotations;

namespace NgVietAnhB7.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        [Required(ErrorMessage = "Category name is required")]
        public string? Name { get; set; }
        //Navigation property
        public List<Product>? Products { get; set; }
    }

}
