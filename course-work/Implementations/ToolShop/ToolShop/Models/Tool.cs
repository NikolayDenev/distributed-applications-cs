using System.ComponentModel.DataAnnotations;

namespace ToolShop.Models
{
    public class Tool
    {
        [Key]

        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; } = "";
        [StringLength(1000)]

        public string Description { get; set; } = " ";

        [StringLength(2000)]
        public string Specifications { get; set; } = " ";

        [StringLength(500)]
        public string ImageUrl { get; set; } = " ";

        [Range(0.01, 10000)]
        public double Price { get; set; }

        [Range(0, 100000)]
        public int Quantity { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public bool IsAvailable { get; set; } = true;

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public int BrandId { get; set; }
        public Brand? Brand { get; set; }



    }
}
