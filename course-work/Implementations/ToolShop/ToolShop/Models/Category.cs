using System.ComponentModel.DataAnnotations;

namespace ToolShop.Models
{
    public class Category
    {
        [Key]

        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = " ";
        [StringLength(500)]
        public string Description { get; set; } = " ";


        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;
        [Range(0, 100)]
        public double Discount { get; set; }
    }
}
