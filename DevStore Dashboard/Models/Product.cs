using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DevStore_Dashboard.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المنتج مطلوب")]
        [StringLength(150)]
        [Display(Name = "اسم المنتج")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "رمز SKU مطلوب")]
        [StringLength(50)]
        public string SKU { get; set; } = string.Empty;

        [Display(Name = "الوصف")]
        public string? Description { get; set; }

        [Required]
        [Range(0.01, 100000, ErrorMessage = "السعر يجب أن يكون أكبر من 0")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "السعر")]
        public decimal Price { get; set; }

        [Required]
        [Range(0, 10000, ErrorMessage = "الكمية لا يمكن أن تكون بالسالب")]
        [Display(Name = "الكمية المتاحة")]
        public int StockQuantity { get; set; }

        [Display(Name = "رابط الصورة")]
        public string ImageUrl { get; set; } = "/images/default-product.png";

        // المفتاح الأجنبي للقسم
        [Display(Name = "القسم")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}