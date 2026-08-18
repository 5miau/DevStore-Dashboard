using System.ComponentModel.DataAnnotations;

namespace DevStore_Dashboard.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم القسم مطلوب")]
        [StringLength(100)]
        [Display(Name = "اسم القسم")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "الوصف")]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // علاقة واحد لعدة مع المنتجات (1 to Many)
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}