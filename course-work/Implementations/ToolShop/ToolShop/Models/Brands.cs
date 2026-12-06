using System.ComponentModel.DataAnnotations;

namespace ToolShop.Models
{
    public class Brand
    {
        [Key]

        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = " ";

        [StringLength(100)]
        public String Country { get; set; } = " ";

        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        [Range(0, 5)]

        public double Rating { get; set; }

    }
}
