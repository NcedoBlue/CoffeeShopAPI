using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClothingWebsiteAPI.Models
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters")]
        public string Name { get; set; }

        [Required]
        [StringLength(500, ErrorMessage = "Description cannot be longer than 500 characters")]
        public string Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, 10000, ErrorMessage = "Price must be between 0.01 and 10,000")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, 10000, ErrorMessage = "Original price must be between 0.01 and 10,000")]
        public decimal? OriginalPrice { get; set; }

        [Required]
        [StringLength(255)]
        public string ImageUrl { get; set; }

        [StringLength(255)]
        public string SecondaryImageUrl1 { get; set; }

        [StringLength(255)]
        public string SecondaryImageUrl2 { get; set; }

        [StringLength(255)]
        public string SecondaryImageUrl3 { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; }

        [StringLength(50)]
        public string SubCategory { get; set; }

        [StringLength(50)]
        public string Gender { get; set; } // "Men", "Women", "Unisex", "Kids"

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative")]
        public int StockQuantity { get; set; }

        [Range(0, int.MaxValue)]
        public int? SoldQuantity { get; set; }

        [StringLength(20)]
        public string Size { get; set; } // "S", "M", "L", "XL", etc.

        [StringLength(50)]
        public string Color { get; set; }

        [StringLength(50)]
        public string Material { get; set; }

        [Range(0, 5)]
        public decimal? AverageRating { get; set; }

        public bool IsFeatured { get; set; } = false;

        public bool IsNewArrival { get; set; } = false;

        public bool OnSale { get; set; } = false;

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        public DateTime? DateModified { get; set; }

        // Navigation properties
        public ICollection<ProductReview> Reviews { get; set; }
        public ICollection<OrderDetail> OrderDetails { get; set; }
    }

    public class ProductReview
    {
        [Key]
        public int ReviewId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        public string UserId { get; set; } // Could reference ApplicationUser if using Identity

        [Required]
        [StringLength(100)]
        public string UserName { get; set; }

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        [StringLength(1000)]
        public string Comment { get; set; }

        public DateTime ReviewDate { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Product Product { get; set; }
    }
}