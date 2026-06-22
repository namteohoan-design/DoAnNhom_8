using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace DoAnNhom_8.Models
{
    public class PostModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Yêu cầu nhập tiêu đề bài viết")]
        [MinLength(5, ErrorMessage = "Tiêu đề phải có ít nhất 5 ký tự")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Yêu cầu nhập nội dung bài viết")]
        public string Content { get; set; }

        public string Image { get; set; } = "noimage.jpg";

        [NotMapped]
        public IFormFile? ImageUpload { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        [Required(ErrorMessage = "Yêu cầu nhập tóm tắt (mô tả ngắn)")]
        [MaxLength(255, ErrorMessage = "Tóm tắt tối đa 255 ký tự")]
        public string Summary { get; set; }
    }
}
