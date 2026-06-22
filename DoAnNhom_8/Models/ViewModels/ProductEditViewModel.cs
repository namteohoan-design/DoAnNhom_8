using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace DoAnNhom_8.Models.ViewModels
{
    public class ProductEditViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        public decimal OldPrice { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public string Size { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh mục")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thương hiệu")]
        public int BrandId { get; set; }

        [Required]
        public StockStatus StockStatus { get; set; }

        public bool IsFeatured { get; set; }
        public bool IsNew { get; set; }
        public bool IsClearance { get; set; }

        public string? ExistingImage { get; set; }
        public string? ExistingImage2 { get; set; }
        public string? ExistingImage3 { get; set; }

        public string? VideoUrl { get; set; }

        public IFormFile? ImageUpload { get; set; }
        public IFormFile? ImageUpload2 { get; set; }
        public IFormFile? ImageUpload3 { get; set; }
        public List<IFormFile>? AuxiliaryImages { get; set; }
    }
}
