using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnNhom_8.Models
{
    [Table("Size")]
    public class SizeModel
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Size { get; set; }
        
        public int? Status { get; set; }
    }
}

