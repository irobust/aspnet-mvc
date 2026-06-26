using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    [Table("Products2")]
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "You must speciy product name")]
        [MaxLength(30)]
        public string Name { get; set; }

        [DataType("nvarchar(255)")]
        public string Description { get; set; }

        [Required]
        [DataType("decimal(9,2)")]
        [Range(0.00, 1000000.00)]
        public decimal Price { get; set; }

        public Category Category { get; set; }

        public ProductStatus Status { get; set; }

    }
}
