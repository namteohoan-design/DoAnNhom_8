using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DoAnNhom_8.Repository.Validation;
using Microsoft.AspNetCore.Http;

namespace DoAnNhom_8.Models
{
    public enum StockStatus
    {
        InStock = 0,
        OutOfStock = 1
    }

    public class ProductModel
    {
        [Key]
        public int Id { get; set; }
    
        [Required(ErrorMessage = "Yêu cầu nhập tên sản phẩm")]
        public string Name { get; set; }
       
        public string? Slug { get; set; }

        [Required(ErrorMessage = "Yêu cầu nhập mô tả sản phẩm"), MinLength(4, ErrorMessage = "Mô tả sản phẩm phải có ít nhất 4 ký tự")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Yêu cầu nhập giá sản phẩm")]
        public decimal Price { get; set; }

        public decimal OldPrice { get; set; } // Giá cũ
        public bool IsDeleted { get; set; } = false; // Indicates if the category has been soft-deleted, default is false.
        public void SoftDelete()
        {
            IsDeleted = true;
            // Bạn có thể cập nhật thêm các trường như Ngày xóa, Người xóa,...
        }
        public int BrandId {  get; set; }
        public BrandModel? Brand { get; set; }
        public int CategoryId { get; set; }
        public CategoryModel? Category { get; set; }

        public string? Image { get; set; } = "noimage.jpg";
        [NotMapped]
        [FileExtension]
        public IFormFile? ImageUpload  { get; set; }
        
        public string? Image2 { get; set; } = "noimage.jpg";
        [NotMapped]
        [FileExtension]
        public IFormFile? ImageUpload2  { get; set; }
        
        public string? Image3 { get; set; } = "noimage.jpg";
        [NotMapped]
        [FileExtension]
        public IFormFile? ImageUpload3  { get; set; }

        [NotMapped]
        public List<IFormFile>? AuxiliaryImages { get; set; }

        public string? VideoUrl { get; set; }

        public int Quantity { get; set; }

        [RegularExpression(@"^(\d+|L|M|Free|\d+L)$", ErrorMessage = "Size không được chứa 'inch' hoặc định dạng không hợp lệ")]
        public string? Size { get; set; }
        public StockStatus StockStatus { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsNew { get; set; }
        public bool IsClearance { get; set; }
    }
}
