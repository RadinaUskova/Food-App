using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;

namespace BussinesLayer
{
    public class Food
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public double Price { get; set; }

        [ForeignKey("User")]
        public string? UserId { get; set; }

        public User? User { get; set; }

        public Food()
        {

        }

        public Food(string name, int quantity, double price, string userId, User user)
        {
            Name = name;
            Quantity = quantity;
            Price = price;
            UserId = userId;
            User = user;
        }
    }
}
