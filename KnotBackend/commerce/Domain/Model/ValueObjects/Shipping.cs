using System; 
using System.ComponentModel.DataAnnotations;

namespace KnotBackend.commerce.Domain.Model.ValueObjects
{
    public record Shipping
    {
        [Required]
        [StringLength(255)]
        public string Address { get; init; }

        [Required]
        [StringLength(100)]
        public string City { get; init; } 

        [Required]
        [StringLength(100)]
        public string District { get; init; }

        [StringLength(255)]
        public string Reference { get; init; } 

        private Shipping() 
        {
            Address = string.Empty;
            City = "Lima Metropolitana"; 
            District = string.Empty;
            Reference = string.Empty;
        }

        public Shipping(string address, string city, string district, string reference)
        {
            if (string.IsNullOrWhiteSpace(address)) throw new ArgumentNullException(nameof(address), "Address cannot be empty.");
            if (string.IsNullOrWhiteSpace(city)) throw new ArgumentNullException(nameof(city), "City cannot be empty.");
            if (string.IsNullOrWhiteSpace(district)) throw new ArgumentNullException(nameof(district), "District cannot be empty.");
            if (string.IsNullOrWhiteSpace(reference)) throw new ArgumentNullException(nameof(reference), "Reference cannot be empty.");

            Address = address;
            City = city;
            District = district;
            Reference = reference;
        }
    }
}
